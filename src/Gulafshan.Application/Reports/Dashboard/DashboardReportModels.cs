namespace Gulafshan.Application.Reports.Dashboard;

/// <summary>
/// Admin dashboard hisoboti — bitta o'qishda barcha vidjetlar uchun ma'lumot.
/// Report read-model: domendan mustaqil, faqat ko'rsatish uchun (kengaytириladigan).
/// </summary>
public sealed record DashboardReportModel
{
    public DashboardPeriod Period { get; init; }
    public DateTime GeneratedAtUtc { get; init; }

    public DashboardKpis Kpis { get; init; } = new();

    /// <summary>Davr bo'yicha jami daromad (grafik sarlavhasi uchun).</summary>
    public decimal RevenueTotal { get; init; }

    /// <summary>Daromad vaqt qatori (chiziqli grafik): bucket'lar bo'yicha.</summary>
    public IReadOnlyList<RevenuePoint> RevenueSeries { get; init; } = [];

    /// <summary>Eng ko'p daromad keltirgan kategoriyalar (donut).</summary>
    public IReadOnlyList<CategoryShare> TopCategories { get; init; } = [];

    /// <summary>Diqqat talab qiladigan ko'rsatkichlar (qatorlar soni).</summary>
    public DashboardAttention Attention { get; init; } = new();
}

/// <summary>To'rtta asosiy KPI — har biri qiymat + oldingi davrga nisbatan trend.</summary>
public sealed record DashboardKpis
{
    public Metric Revenue { get; init; } = new();
    public Metric Orders { get; init; } = new();
    public Metric NewSellers { get; init; } = new();
    public Metric Commission { get; init; } = new();
}

/// <summary>Bitta ko'rsatkich — joriy qiymat, oldingi davr qiymati va o'zgarish foizi.</summary>
public sealed record Metric
{
    public decimal Value { get; init; }
    public decimal PreviousValue { get; init; }
    public double TrendPercent { get; init; }
}

public sealed record RevenuePoint
{
    public string Label { get; init; } = string.Empty;
    public decimal Value { get; init; }
}

public sealed record CategoryShare
{
    public Guid CategoryId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Revenue { get; init; }
    public double SharePercent { get; init; }
}

public sealed record DashboardAttention
{
    public int PendingApplications { get; init; }
    public int PendingPayments { get; init; }
    public int OutOfStockProducts { get; init; }
}
