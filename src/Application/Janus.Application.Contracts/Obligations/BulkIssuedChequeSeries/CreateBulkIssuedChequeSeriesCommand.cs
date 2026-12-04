using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.BulkIssuedChequeSeries;

public sealed record CreateBulkIssuedChequeSeriesCommand(
    Guid LedgerId,
    string TitlePrefix,
    ulong ObligationAccountId,
    string CurrencyCode,
    decimal Amount,
    int Count,
    DateOnly FirstDueOn,
    int IntervalDays,
    Guid? ChequeBookId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<BulkIssuedChequeSeriesResultDto>;