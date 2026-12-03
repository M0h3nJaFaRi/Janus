namespace Janus.Application.Contracts.Budgeting;

/// <summary>Result of distributing a funding pool across goals.</summary>
public sealed record GoalPoolAllocationResultDto(
    decimal PoolAmount,
    decimal UnassignedAmount,
    IReadOnlyList<GoalAllocationLineDto> Lines);