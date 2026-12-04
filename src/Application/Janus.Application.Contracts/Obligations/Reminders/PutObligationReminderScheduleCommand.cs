using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed record PutObligationReminderScheduleCommand(
    Guid LedgerId,
    Guid ObligationId,
    bool IsEnabled,
    IReadOnlyList<ObligationReminderStageDto> Stages,
    Guid IdempotencyId) : IIdempotentCommand<ObligationReminderScheduleDto>;