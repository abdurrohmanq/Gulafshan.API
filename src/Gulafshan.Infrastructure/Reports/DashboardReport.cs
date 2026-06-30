using System.Globalization;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Reports.Dashboard;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Infrastructure.Reports;

/// <summary>
/// Admin dashboard hisoboti. Har bir blok alohida, optimallashtirilgan agregat so'rov:
/// KPI (joriy + oldingi davr bitta so'rovda), daromad vaqt qatori (DB'da GroupBy),
/// kategoriya ulushlari, diqqat sanoqlari. Domain'ga yozmaydi — faqat o'qish.
/// </summary>
internal sealed class DashboardReport(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IDashboardReport
{
    /// <summary>Platforma komissiyasi (daromaddan). TODO: kelajakda do'kon/kategoriya bo'yicha sozlanadi.</summary>
    private const decimal CommissionRate = 0.10m;

    private enum Bucket { Hour, Day, Month }

    public async Task<DashboardReportModel> GenerateAsync(
        DashboardPeriod period,
        CancellationToken cancellationToken)
    {
        var range = ResolveRange(period);

        var sales = await GetSalesAsync(range, cancellationToken);
        var sellers = await GetNewSellersAsync(range, cancellationToken);
        var series = await GetRevenueSeriesAsync(range, cancellationToken);
        var categories = await GetTopCategoriesAsync(range, cancellationToken);
        var attention = await GetAttentionAsync(cancellationToken);

        return new DashboardReportModel
        {
            Period = period,
            GeneratedAtUtc = DateTime.UtcNow,
            RevenueTotal = sales.CurrentRevenue,
            Kpis = new DashboardKpis
            {
                Revenue = Metric(sales.CurrentRevenue, sales.PreviousRevenue),
                Orders = Metric(sales.CurrentOrders, sales.PreviousOrders),
                NewSellers = Metric(sellers.Current, sellers.Previous),
                Commission = Metric(sales.CurrentRevenue * CommissionRate, sales.PreviousRevenue * CommissionRate)
            },
            RevenueSeries = series,
            TopCategories = categories,
            Attention = attention
        };
    }

    // ─────────────────────────── KPI: sotuvlar (joriy + oldingi) ───────────────────────────

    private async Task<SalesAggregate> GetSalesAsync(PeriodRange range, CancellationToken cancellationToken)
    {
        // Bitta so'rovda joriy va oldingi davr — shartли yig'indilar bilan.
        var result = await db.Orders
            .AsNoTracking()
            .Where(o => o.PlacedAtUtc >= range.PreviousStart
                        && o.PlacedAtUtc < range.CurrentEnd
                        && o.Status != OrderStatus.Cancelled)
            .GroupBy(_ => 1)
            .Select(g => new SalesAggregate
            {
                CurrentRevenue = g.Sum(o => o.PlacedAtUtc >= range.CurrentStart ? o.Total : 0m),
                PreviousRevenue = g.Sum(o => o.PlacedAtUtc < range.CurrentStart ? o.Total : 0m),
                CurrentOrders = g.Sum(o => o.PlacedAtUtc >= range.CurrentStart ? 1 : 0),
                PreviousOrders = g.Sum(o => o.PlacedAtUtc < range.CurrentStart ? 1 : 0)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return result ?? new SalesAggregate();
    }

    // ─────────────────────────── KPI: yangi sotuvchilar ───────────────────────────

    private async Task<(int Current, int Previous)> GetNewSellersAsync(PeriodRange range, CancellationToken cancellationToken)
    {
        var result = await db.Sellers
            .AsNoTracking()
            .Where(s => s.CreatedAt >= range.PreviousStartOffset && s.CreatedAt < range.CurrentEndOffset)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Current = g.Sum(s => s.CreatedAt >= range.CurrentStartOffset ? 1 : 0),
                Previous = g.Sum(s => s.CreatedAt < range.CurrentStartOffset ? 1 : 0)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return (result?.Current ?? 0, result?.Previous ?? 0);
    }

    // ─────────────────────────── Daromad vaqt qatori (grafik) ───────────────────────────

    private async Task<IReadOnlyList<RevenuePoint>> GetRevenueSeriesAsync(PeriodRange range, CancellationToken cancellationToken)
    {
        var orders = db.Orders
            .AsNoTracking()
            .Where(o => o.PlacedAtUtc >= range.CurrentStart
                        && o.PlacedAtUtc < range.CurrentEnd
                        && o.Status != OrderStatus.Cancelled);

        // DB'da bucket bo'yicha agregatsiya — keyin C#'da bo'sh bucket'lar 0 bilan to'ldiriladi.
        var grouped = range.Bucket switch
        {
            Bucket.Hour => await orders
                .GroupBy(o => o.PlacedAtUtc.Hour)
                .Select(g => new BucketSum { Key = g.Key, Total = g.Sum(o => o.Total) })
                .ToListAsync(cancellationToken),

            Bucket.Month => await orders
                .GroupBy(o => new { o.PlacedAtUtc.Year, o.PlacedAtUtc.Month })
                .Select(g => new BucketSum { Key = g.Key.Year * 100 + g.Key.Month, Total = g.Sum(o => o.Total) })
                .ToListAsync(cancellationToken),

            _ => await orders
                .GroupBy(o => o.PlacedAtUtc.Date)
                .Select(g => new BucketSum { DateKey = g.Key, Total = g.Sum(o => o.Total) })
                .ToListAsync(cancellationToken)
        };

        return BuildSeries(range, grouped);
    }

    private static IReadOnlyList<RevenuePoint> BuildSeries(PeriodRange range, List<BucketSum> grouped)
    {
        var points = new List<RevenuePoint>();

        if (range.Bucket == Bucket.Hour)
        {
            var map = grouped.ToDictionary(x => x.Key, x => x.Total);
            for (var hour = 0; hour < 24; hour++)
                points.Add(new RevenuePoint { Label = $"{hour:00}:00", Value = map.GetValueOrDefault(hour) });
            return points;
        }

        if (range.Bucket == Bucket.Month)
        {
            var map = grouped.ToDictionary(x => x.Key, x => x.Total);
            var cursor = new DateTime(range.CurrentStart.Year, range.CurrentStart.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            while (cursor < range.CurrentEnd)
            {
                var key = cursor.Year * 100 + cursor.Month;
                points.Add(new RevenuePoint { Label = cursor.ToString("MM.yyyy", CultureInfo.InvariantCulture), Value = map.GetValueOrDefault(key) });
                cursor = cursor.AddMonths(1);
            }
            return points;
        }

        var dayMap = grouped.ToDictionary(x => x.DateKey, x => x.Total);
        for (var day = range.CurrentStart.Date; day < range.CurrentEnd; day = day.AddDays(1))
            points.Add(new RevenuePoint { Label = day.ToString("dd.MM", CultureInfo.InvariantCulture), Value = dayMap.GetValueOrDefault(day) });
        return points;
    }

    // ─────────────────────────── Kategoriya ulushlari (donut) ───────────────────────────

    private async Task<IReadOnlyList<CategoryShare>> GetTopCategoriesAsync(PeriodRange range, CancellationToken cancellationToken)
    {
        var grouped = await db.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.PlacedAtUtc >= range.CurrentStart
                         && oi.Order.PlacedAtUtc < range.CurrentEnd
                         && oi.Order.Status != OrderStatus.Cancelled)
            .GroupBy(oi => oi.Variant.Product.CategoryId)
            .Select(g => new { CategoryId = g.Key, Revenue = g.Sum(x => x.TotalPrice) })
            .OrderByDescending(x => x.Revenue)
            .Take(6)
            .ToListAsync(cancellationToken);

        if (grouped.Count == 0)
            return [];

        var ids = grouped.Select(x => x.CategoryId).ToList();
        var categories = await db.Categories
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToListAsync(cancellationToken);

        var language = workContext.Language;
        var total = grouped.Sum(x => x.Revenue);

        return grouped
            .Select(x =>
            {
                var category = categories.FirstOrDefault(c => c.Id == x.CategoryId);
                return new CategoryShare
                {
                    CategoryId = x.CategoryId,
                    Name = category is null ? string.Empty : category.GetLocalizedName(language),
                    Revenue = x.Revenue,
                    SharePercent = total > 0 ? Math.Round((double)(x.Revenue / total) * 100, 1) : 0
                };
            })
            .ToList();
    }

    // ─────────────────────────── Diqqat sanoqlari ───────────────────────────

    private async Task<DashboardAttention> GetAttentionAsync(CancellationToken cancellationToken)
    {
        var pendingApplications = await db.Sellers
            .AsNoTracking()
            .CountAsync(s => s.Status == SellerStatus.Pending, cancellationToken);

        var pendingPayments = await db.Payments
            .AsNoTracking()
            .CountAsync(p => p.Status == PaymentStatus.Pending, cancellationToken);

        var outOfStockProducts = await db.Products
            .AsNoTracking()
            .CountAsync(p => !p.Variants.Any(v => v.IsActive && v.StockQuantity - v.ReservedQuantity > 0), cancellationToken);

        return new DashboardAttention
        {
            PendingApplications = pendingApplications,
            PendingPayments = pendingPayments,
            OutOfStockProducts = outOfStockProducts
        };
    }

    // ─────────────────────────── Yordamchilar ───────────────────────────

    private static Metric Metric(decimal current, decimal previous) => new()
    {
        Value = current,
        PreviousValue = previous,
        TrendPercent = TrendPercent(current, previous)
    };

    private static double TrendPercent(decimal current, decimal previous)
    {
        if (previous == 0)
            return current > 0 ? 100 : 0;
        return Math.Round((double)((current - previous) / previous) * 100, 1);
    }

    private static PeriodRange ResolveRange(DashboardPeriod period)
    {
        var now = DateTime.UtcNow;
        var todayStart = now.Date;

        return period switch
        {
            DashboardPeriod.Today => Make(todayStart, todayStart.AddDays(1), Bucket.Hour),
            DashboardPeriod.Week => Make(todayStart.AddDays(-6), todayStart.AddDays(1), Bucket.Day),
            DashboardPeriod.Month => Make(todayStart.AddDays(-29), todayStart.AddDays(1), Bucket.Day),
            _ => Make(
                new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-11),
                new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1),
                Bucket.Month)
        };
    }

    private static PeriodRange Make(DateTime start, DateTime end, Bucket bucket)
    {
        var length = end - start;
        return new PeriodRange
        {
            CurrentStart = start,
            CurrentEnd = end,
            PreviousStart = start - length,
            Bucket = bucket
        };
    }

    private sealed record SalesAggregate
    {
        public decimal CurrentRevenue { get; init; }
        public decimal PreviousRevenue { get; init; }
        public int CurrentOrders { get; init; }
        public int PreviousOrders { get; init; }
    }

    private sealed class BucketSum
    {
        public int Key { get; init; }
        public DateTime DateKey { get; init; }
        public decimal Total { get; init; }
    }

    private sealed record PeriodRange
    {
        public DateTime CurrentStart { get; init; }
        public DateTime CurrentEnd { get; init; }
        public DateTime PreviousStart { get; init; }
        public Bucket Bucket { get; init; }

        public DateTimeOffset CurrentStartOffset => new(CurrentStart, TimeSpan.Zero);
        public DateTimeOffset CurrentEndOffset => new(CurrentEnd, TimeSpan.Zero);
        public DateTimeOffset PreviousStartOffset => new(PreviousStart, TimeSpan.Zero);
    }
}
