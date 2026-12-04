namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed record PutObligationReminderScheduleRequest(bool IsEnabled, IReadOnlyList<ObligationReminderStageDto> Stages);