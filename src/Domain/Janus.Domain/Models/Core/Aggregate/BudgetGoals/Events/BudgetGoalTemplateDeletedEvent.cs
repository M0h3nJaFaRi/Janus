using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal template is deleted.</summary>
public sealed record BudgetGoalTemplateDeletedEvent(Guid LedgerId, Guid TemplateId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);