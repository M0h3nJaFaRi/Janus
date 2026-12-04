using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed record GetObligationReminderScheduleQuery(Guid LedgerId, Guid ObligationId)
    : IQuery<ObligationReminderScheduleDto?>;