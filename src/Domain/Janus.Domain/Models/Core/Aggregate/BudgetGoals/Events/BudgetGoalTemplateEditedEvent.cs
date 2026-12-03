using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal template is edited.</summary>
public sealed record BudgetGoalTemplateEditedEvent(Guid LedgerId, Guid TemplateId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);