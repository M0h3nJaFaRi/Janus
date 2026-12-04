namespace Janus.Application.Contracts.Obligations.CreateIssuedCheque;

public sealed record CreateIssuedChequeRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    DateOnly DueOn,
    decimal Amount,
    string? SayadId,
    string? BankName,
    string? ChequeNumber,
    string? Memo);