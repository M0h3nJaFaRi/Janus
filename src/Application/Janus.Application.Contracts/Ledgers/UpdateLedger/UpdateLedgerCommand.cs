using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.UpdateLedger;

public sealed record UpdateLedgerCommand(
    Guid LedgerId,
    string Name,
    string? BaseCurrencyCode,
    Guid IdempotencyId) : IIdempotentCommand<LedgerDto>;