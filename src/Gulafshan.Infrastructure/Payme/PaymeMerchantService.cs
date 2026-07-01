using System.Text;
using System.Text.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Payme;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Payme;

internal sealed class PaymeMerchantService(
    IApplicationDbContext db,
    IPaymentConfirmationService confirmation,
    IOptions<PaymeSettings> options,
    ILogger<PaymeMerchantService> logger)
    : IPaymeMerchantService
{
    private const long TransactionTimeoutMs = 43_200_000; // 12 soat
    private readonly PaymeSettings _settings = options.Value;

    public bool IsAuthorized(string? authorizationHeader)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(authorizationHeader) || string.IsNullOrWhiteSpace(_settings.MerchantKey))
                return false;

            var parts = authorizationHeader.Split(' ');
            if (parts.Length != 2 || !parts[0].Equals("Basic", StringComparison.OrdinalIgnoreCase))
                return false;

            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));
            var separator = decoded.IndexOf(':');
            if (separator < 0)
                return false;

            var login = decoded[..separator];
            var password = decoded[(separator + 1)..];
            return login.Equals("Paycom", StringComparison.OrdinalIgnoreCase) && password == _settings.MerchantKey;
        }
        catch
        {
            return false;
        }
    }

    public Task<PaymeMerchantResponse> HandleAsync(PaymeMerchantRequest request, CancellationToken cancellationToken)
        => request.Method switch
        {
            "CheckPerformTransaction" => CheckPerformTransaction(request, cancellationToken),
            "CreateTransaction" => CreateTransaction(request, cancellationToken),
            "PerformTransaction" => PerformTransaction(request, cancellationToken),
            "CancelTransaction" => CancelTransaction(request, cancellationToken),
            "CheckTransaction" => CheckTransaction(request, cancellationToken),
            "GetStatement" => GetStatement(request, cancellationToken),
            _ => Task.FromResult(Error(request, PaymeTransactionError.MethodNotFound))
        };

    private async Task<PaymeMerchantResponse> CheckPerformTransaction(PaymeMerchantRequest request, CancellationToken ct)
    {
        var model = Parse(request);
        var validation = await ValidatePayment(model, onlyPayable: true, ct);
        if (validation.Error != PaymeTransactionError.Ok)
            return Error(request, validation.Error, validation.Data);

        // Fiskal detal: OrderItem → Variant → Product → Category (barg). MXIK/package_code/vat KATEGORIYAdan.
        var items = await (
            from item in db.OrderItems
            where item.OrderId == validation.OrderId
            join variant in db.ProductVariants on item.VariantId equals variant.Id
            join product in db.Products on variant.ProductId equals product.Id
            join category in db.Categories on product.CategoryId equals category.Id
            select new
            {
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                category.MxikCode,
                category.PackageCode,
                category.VatPercent
            }).ToListAsync(ct);

        var detailItems = items.Select(x => new
        {
            title = x.ProductName,
            price = PaymeAmount.ToTiyin(x.UnitPrice),
            count = x.Quantity,
            code = x.MxikCode,
            package_code = x.PackageCode,
            vat_percent = x.VatPercent ?? 0m
        }).ToList();

        return Success(request, new { allow = true, detail = new { receipt_type = 0, items = detailItems } });
    }

    private async Task<PaymeMerchantResponse> CreateTransaction(PaymeMerchantRequest request, CancellationToken ct)
    {
        var model = Parse(request);
        var validation = await ValidatePayment(model, onlyPayable: true, ct);
        if (validation.Error != PaymeTransactionError.Ok)
            return Error(request, validation.Error, validation.Data);

        var existing = await GetByPaymeId(model?.Id, ct);
        if (existing is null)
        {
            var another = await db.PaymeTransactions.FirstOrDefaultAsync(
                x => x.PaymentId == validation.PaymentId
                  && x.State == PaymeTransactionState.Created
                  && x.PaymeTransactionId != model!.Id, ct);
            if (another is not null)
                return Error(request, PaymeTransactionError.OrderInProcess);

            existing = PaymeTransaction.Create(
                model!.Id!, validation.PaymentId, validation.OrderId, model.Amount, model.Time, PaymeAmount.NowMilliseconds());
            db.PaymeTransactions.Add(existing);
            await db.SaveChangesAsync(ct);
        }
        else if (IsTimedOut(existing))
        {
            existing.CancelByTimeout(PaymeAmount.NowMilliseconds());
            await db.SaveChangesAsync(ct);
            return Error(request, PaymeTransactionError.ImpossibleOperation);
        }

        return Success(request, new
        {
            create_time = existing.CreateTime,
            transaction = existing.Id.ToString(),
            state = (int)existing.State
        });
    }

    private async Task<PaymeMerchantResponse> PerformTransaction(PaymeMerchantRequest request, CancellationToken ct)
    {
        var model = Parse(request);
        var transaction = await GetByPaymeId(model?.Id, ct);
        if (transaction is null)
            return Error(request, PaymeTransactionError.TransactionNotFound);

        if (IsTimedOut(transaction))
        {
            transaction.CancelByTimeout(PaymeAmount.NowMilliseconds());
            await db.SaveChangesAsync(ct);
            return Error(request, PaymeTransactionError.ImpossibleOperation);
        }

        if (transaction.State == PaymeTransactionState.Created)
        {
            transaction.Perform(PaymeAmount.NowMilliseconds());

            var payment = await db.Payments
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.Id == transaction.PaymentId, ct);
            if (payment is not null)
                await confirmation.ConfirmAsync(payment, transaction.PaymeTransactionId, ct);

            await db.SaveChangesAsync(ct);

            // DBS: to'langan buyurtma endi sellerga boradi (bildirishnoma).
            await confirmation.NotifyNewOrderAsync(transaction.OrderId, ct);
        }

        return Success(request, new
        {
            perform_time = transaction.PerformTime,
            transaction = transaction.Id.ToString(),
            state = (int)transaction.State
        });
    }

    private async Task<PaymeMerchantResponse> CancelTransaction(PaymeMerchantRequest request, CancellationToken ct)
    {
        var model = Parse(request);
        var transaction = await GetByPaymeId(model?.Id, ct);
        if (transaction is null)
            return Error(request, PaymeTransactionError.TransactionNotFound);

        var payment = await db.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == transaction.PaymentId, ct);

        if (payment?.Order is not null && payment.Order.Status == OrderStatus.Delivered)
            return Error(request, PaymeTransactionError.OrderCompleted);

        var firstCancel = transaction.CancelTime == 0;
        var reason = model?.Reason is int r ? (PaymeCancelReason)r : PaymeCancelReason.Exception;
        transaction.Cancel(reason, PaymeAmount.NowMilliseconds());

        if (firstCancel && payment is not null)
            confirmation.Cancel(payment, "Payme: bekor qilindi");

        await db.SaveChangesAsync(ct);

        return Success(request, new
        {
            cancel_time = transaction.CancelTime,
            transaction = transaction.Id.ToString(),
            state = (int)transaction.State
        });
    }

    private async Task<PaymeMerchantResponse> CheckTransaction(PaymeMerchantRequest request, CancellationToken ct)
    {
        var model = Parse(request);
        var transaction = await GetByPaymeId(model?.Id, ct);
        if (transaction is null)
            return Error(request, PaymeTransactionError.TransactionNotFound);

        if (IsTimedOut(transaction))
        {
            transaction.CancelByTimeout(PaymeAmount.NowMilliseconds());
            await db.SaveChangesAsync(ct);
        }

        return Success(request, new
        {
            create_time = transaction.CreateTime,
            perform_time = transaction.PerformTime,
            cancel_time = transaction.CancelTime,
            transaction = transaction.Id.ToString(),
            state = (int)transaction.State,
            reason = transaction.Reason.HasValue ? (int?)transaction.Reason.Value : null
        });
    }

    private async Task<PaymeMerchantResponse> GetStatement(PaymeMerchantRequest request, CancellationToken ct)
    {
        PaymeStatementParams? model;
        try
        {
            model = request.Params.Deserialize<PaymeStatementParams>(PaymeJson.Options);
        }
        catch
        {
            return Error(request, PaymeTransactionError.JsonParsing);
        }

        if (model is null)
            return Error(request, PaymeTransactionError.JsonParsing);

        var rows = await db.PaymeTransactions
            .Where(x => x.CreateTime >= model.From && x.CreateTime <= model.To)
            .OrderBy(x => x.CreateTime)
            .Select(x => new
            {
                x.PaymeTransactionId, x.Time, x.Amount, x.PaymentId, x.OrderId,
                x.CreateTime, x.PerformTime, x.CancelTime, x.Id, x.State, x.Reason
            })
            .ToListAsync(ct);

        var transactions = rows.Select(x => new
        {
            id = x.PaymeTransactionId,
            time = x.Time,
            amount = x.Amount,
            account = new { payment_id = x.PaymentId.ToString(), order_id = x.OrderId.ToString() },
            create_time = x.CreateTime,
            perform_time = x.PerformTime,
            cancel_time = x.CancelTime,
            transaction = x.Id.ToString(),
            state = (int)x.State,
            reason = x.Reason.HasValue ? (int?)x.Reason.Value : null
        }).ToList();

        return Success(request, new { transactions });
    }

    public PaymeMerchantResponse ParseError(PaymeMerchantRequest? request)
        => Error(request, PaymeTransactionError.JsonParsing);

    public PaymeMerchantResponse AuthorizationFailed(PaymeMerchantRequest request)
        => Error(request, PaymeTransactionError.AccessDenied);

    // ── Yordamchilar ──

    private async Task<PaymentValidation> ValidatePayment(PaymeTransactionParams? model, bool onlyPayable, CancellationToken ct)
    {
        if (model?.Account is null || string.IsNullOrWhiteSpace(model.Account.PaymentId)
            || !Guid.TryParse(model.Account.PaymentId, out var paymentId))
            return PaymentValidation.Fail(PaymeTransactionError.AccountRequired, "payment_id");

        var payment = await db.Payments
            .Select(p => new { p.Id, p.Amount, p.Method, p.Type, p.Status, OrderId = p.OrderId, OrderStatus = p.Order.Status })
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct);

        if (payment is null || payment.Method != PaymentMethod.Payme || payment.Type != PaymentType.Payment)
            return PaymentValidation.Fail(PaymeTransactionError.ClientDataInvalid, "payment_id");

        if (PaymeAmount.ToTiyin(payment.Amount) != model.Amount)
            return PaymentValidation.Fail(PaymeTransactionError.IncorrectAmount);

        if (onlyPayable && (IsFinished(payment.OrderStatus) || payment.Status != PaymentStatus.Pending))
            return PaymentValidation.Fail(PaymeTransactionError.ImpossibleOperation);

        return PaymentValidation.Ok(payment.Id, payment.OrderId);
    }

    private async Task<PaymeTransaction?> GetByPaymeId(string? paymeTransactionId, CancellationToken ct)
        => string.IsNullOrWhiteSpace(paymeTransactionId)
            ? null
            : await db.PaymeTransactions.FirstOrDefaultAsync(x => x.PaymeTransactionId == paymeTransactionId, ct);

    private static bool IsTimedOut(PaymeTransaction transaction)
    {
        if (transaction.State != PaymeTransactionState.Created)
            return false;

        var createdAt = transaction.Time > 0 ? transaction.Time : transaction.CreateTime;
        return createdAt > 0 && PaymeAmount.NowMilliseconds() - createdAt >= TransactionTimeoutMs;
    }

    private static bool IsFinished(OrderStatus status)
        => status is OrderStatus.Delivered or OrderStatus.Cancelled;

    private static PaymeTransactionParams? Parse(PaymeMerchantRequest request)
    {
        try
        {
            return request.Params.Deserialize<PaymeTransactionParams>(PaymeJson.Options);
        }
        catch
        {
            return null;
        }
    }

    private static PaymeMerchantResponse Success(PaymeMerchantRequest request, object result)
        => new() { Id = GetId(request), Result = result };

    private PaymeMerchantResponse Error(PaymeMerchantRequest? request, PaymeTransactionError error, string? data = null)
    {
        logger.LogWarning("Payme merchant error {Code}, method {Method}, data {Data}", (int)error, request?.Method, data);
        return new PaymeMerchantResponse
        {
            Id = GetId(request),
            Error = new PaymeMerchantError { Code = (int)error, Message = GetErrorMessage(error), Data = data }
        };
    }

    private static object? GetId(PaymeMerchantRequest? request)
        => request is null || request.Id.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null
            ? null
            : request.Id;

    private static PaymeLanguage GetErrorMessage(PaymeTransactionError error) => error switch
    {
        PaymeTransactionError.AccessDenied => Language("Access denied", "Доступ запрещен", "Ruxsat yo'q"),
        PaymeTransactionError.ClientDataInvalid => Language("Order not found", "Заказ не найден", "Buyurtma topilmadi"),
        PaymeTransactionError.IncorrectAmount => Language("Incorrect amount", "Неправильная сумма", "Summa noto'g'ri"),
        PaymeTransactionError.TransactionNotFound => Language("Transaction not found", "Транзакция не найдена", "Tranzaksiya topilmadi"),
        PaymeTransactionError.OrderInProcess => Language("Order payment in progress", "Оплата заказа уже в процессе", "Buyurtma to'lovi jarayonda"),
        PaymeTransactionError.MethodNotFound => Language("Method not found", "Метод не найден", "Metod topilmadi"),
        PaymeTransactionError.JsonParsing => Language("JSON parsing error", "Ошибка при обработке JSON", "JSON xatosi"),
        _ => Language("Unable to perform operation", "Невозможно выполнить операцию", "Operatsiyani bajarib bo'lmaydi")
    };

    private static PaymeLanguage Language(string en, string ru, string uz) => new() { En = en, Ru = ru, Uz = uz };

    private readonly record struct PaymentValidation(PaymeTransactionError Error, string? Data, Guid PaymentId, Guid OrderId)
    {
        public static PaymentValidation Ok(Guid paymentId, Guid orderId) => new(PaymeTransactionError.Ok, null, paymentId, orderId);
        public static PaymentValidation Fail(PaymeTransactionError error, string? data = null) => new(error, data, Guid.Empty, Guid.Empty);
    }
}
