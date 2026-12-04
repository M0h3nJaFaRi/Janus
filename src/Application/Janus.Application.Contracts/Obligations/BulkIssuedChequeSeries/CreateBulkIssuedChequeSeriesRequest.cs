namespace Janus.Application.Contracts.Obligations.BulkIssuedChequeSeries;

public sealed record CreateBulkIssuedChequeSeriesRequest(
    string TitlePrefix,
    ulong ObligationAccountId,
    string CurrencyCode,
    decimal Amount,
    int Count,
    DateOnly FirstDueOn,
    int IntervalDays,
    Guid? ChequeBookId,
    string? Memo);