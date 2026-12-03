namespace Janus.Application.Contracts.Budgeting;

/// <summary>One goal line from priority allocation.</summary>
public sealed record GoalAllocationLineDto(Guid GoalId, string GoalName, decimal AssignedAmount);