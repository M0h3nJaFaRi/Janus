using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.UpsertAllocation;

public sealed record UpsertBudgetCategoryAllocationCommand(
    Guid LedgerId,
    Guid PeriodId,
    Guid CategoryId,
    decimal PlannedAmount,
    BudgetRolloverPolicyApi RolloverPolicy,
    decimal RolloverCarryIn,
    Guid IdempotencyId) : IIdempotentCommand<BudgetCategoryAllocationDto>;