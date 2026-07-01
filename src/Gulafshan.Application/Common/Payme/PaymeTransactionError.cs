namespace Gulafshan.Application.Common.Payme;

/// <summary>Payme JSON-RPC xato kodlari (protokol qiymatlari).</summary>
public enum PaymeTransactionError
{
    Ok = 0,
    MethodNotPost = -32300,
    JsonParsing = -32700,
    RequiredField = -32600,
    MethodNotFound = -32601,
    AccessDenied = -32504,
    InternalError = -32400,
    IncorrectAmount = -31001,
    TransactionNotFound = -31003,
    OrderCompleted = -31007, // buyurtma to'liq bajarilgan — bekor qilib bo'lmaydi
    ImpossibleOperation = -31008,
    ClientDataInvalid = -31050,
    OrderInProcess = -31051,
    AccountRequired = -31099
}
