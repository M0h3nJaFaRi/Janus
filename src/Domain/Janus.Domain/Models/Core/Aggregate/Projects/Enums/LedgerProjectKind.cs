namespace Janus.Domain.Models.Core.Aggregate.Projects.Enums;

/// <summary>Trip, project, or one-off event grouping (PRJ-01).</summary>
public enum LedgerProjectKind : byte
{
    Project = 1,
    Trip = 2,
    Event = 3,
}