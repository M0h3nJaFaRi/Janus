namespace Janus.Application.Contracts.Obligations.CreateReceivedCheque;

public sealed record CreateReceivedChequeRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    DateOnly DueOn,
    decimal Amount,
    string? SayadId,
    string? BankName,
    string? ChequeNumber,
    string? Memo);