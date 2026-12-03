using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

/// <summary>Schedules pending occurrences and posts due items (scheduler, LED-10).</summary>
public sealed record MaterializeDueRecurringTransactionsCommand(DateOnly AsOfDate, Guid IdempotencyId)
    : IIdempotentCommand<MaterializeDueRecurringTransactionsResultDto>, IAllowAnonymous;