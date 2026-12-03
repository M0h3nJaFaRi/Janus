using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal template is created.</summary>
public sealed record BudgetGoalTemplateCreatedEvent(Guid LedgerId, Guid TemplateId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);