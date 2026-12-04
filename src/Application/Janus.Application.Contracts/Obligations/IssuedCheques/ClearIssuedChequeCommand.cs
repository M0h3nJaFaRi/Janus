using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.IssuedCheques;

public sealed record ClearIssuedChequeCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ClearedOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<ClearChequeResultDto>;