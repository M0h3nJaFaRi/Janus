namespace Janus.Application.Contracts.Obligations.CreateUtilityBill;

public sealed record CreateUtilityBillRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string ProviderName,
    string BillId,
    string PaymentId,
    DateOnly DueOn,
    decimal Amount,
    string? Memo);