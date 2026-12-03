using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GoalAllocation;

public sealed record SimulateGoalPoolAllocationQuery(Guid LedgerId, decimal PoolAmount) : IQuery<GoalPoolAllocationResultDto>;