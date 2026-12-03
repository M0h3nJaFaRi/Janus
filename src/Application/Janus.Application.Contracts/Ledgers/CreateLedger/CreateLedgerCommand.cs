using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.CreateLedger;

public sealed record CreateLedgerCommand(
    string Name,
    string? BaseCurrencyCode,
    Guid IdempotencyId) : IIdempotentCommand<LedgerDto>;