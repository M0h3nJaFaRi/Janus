using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ReceivedCheques;

public sealed record ClearReceivedChequeCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ClearedOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<ClearChequeResultDto>;