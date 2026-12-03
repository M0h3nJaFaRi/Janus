using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GoalAllocation;

public sealed record ApplyGoalPoolAllocationCommand(
    Guid LedgerId,
    Guid PeriodId,
    decimal PoolAmount,
    Guid IdempotencyId) : IIdempotentCommand<GoalPoolAllocationResultDto>;