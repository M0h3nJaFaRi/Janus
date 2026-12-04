using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed record RefreshObligationReminderTriggersCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<RefreshObligationReminderTriggersResultDto>;

public sealed record RefreshAllObligationReminderTriggersCommand(int BatchSize, Guid IdempotencyId)
    : IIdempotentCommand<RefreshObligationReminderTriggersResultDto>, IAllowAnonymous;

public sealed record ProcessDueObligationReminderTriggersCommand(DateTimeOffset AsOfUtc, int BatchSize, Guid IdempotencyId)
    : IIdempotentCommand<ProcessDueReminderTriggersResultDto>, IAllowAnonymous;