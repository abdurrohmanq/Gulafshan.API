namespace Gulafshan.Domain.Enums;

/// <summary>Payme merchant tranzaksiyasi holati (Payme protokoli qiymatlari).</summary>
public enum PaymeTransactionState
{
    OnCreate = 0,
    Created = 1,
    Success = 2,
    CanceledAfterCreate = -1,
    CanceledAfterSuccess = -2
}
