using System.Text.Json;
using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Obligations.Reminders;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Repository;

namespace Janus.Application.Obligations;

internal static class ReminderAuthorization
{
    public static Task<AuthorizationResult> EditorAsync<T>(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, ledgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);

    public static Task<AuthorizationResult> ViewerAsync<T>(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, ledgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class PutObligationReminderScheduleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PutObligationReminderScheduleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PutObligationReminderScheduleCommand request, CancellationToken cancellationToken) =>
        ReminderAuthorization.EditorAsync<PutObligationReminderScheduleCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class PutObligationReminderScheduleCommandHandler(
    ILedgerRepository ledgers,
    IObligationRepository obligations,
    IObligationReminderScheduleRepository schedules,
    IObligationReminderTriggerRepository triggers,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PutObligationReminderScheduleCommand, ObligationReminderScheduleDto>
{
    public async Task<ObligationReminderScheduleDto> HandleAsync(PutObligationReminderScheduleCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligation = await obligations.GetByIdForReminderRefreshAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        var stages = request.Stages
            .Select(s => (s.DaysBeforeDue, s.Channel.ToDomain(), s.LocalFireTime))
            .ToArray();

        var existing = await schedules.GetByObligationIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false);
        ObligationReminderSchedule schedule;
        if (existing is null)
        {
            schedule = ObligationReminderSchedule.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                request.ObligationId,
                stages,
                request.IsEnabled,
                occurredAtUtc: clock.UtcNow);
            await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            schedule = existing;
            var incoming = ObligationReminderSchedule.Create(
                existing.Id,
                request.LedgerId,
                request.ObligationId,
                stages,
                request.IsEnabled,
                occurredAtUtc: clock.UtcNow);
            schedule.Update(incoming, occurredAtUtc: clock.UtcNow);
        }

        await ObligationReminderTriggerRefresh.RefreshAsync(schedule, obligation, triggers, clock, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return schedule.ToDto();
    }
}

internal sealed class GetObligationReminderScheduleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetObligationReminderScheduleQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetObligationReminderScheduleQuery request, CancellationToken cancellationToken) =>
        ReminderAuthorization.ViewerAsync<GetObligationReminderScheduleQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetObligationReminderScheduleQueryHandler(IObligationReminderScheduleRepository schedules)
    : IQueryHandler<GetObligationReminderScheduleQuery, ObligationReminderScheduleDto?>
{
    public async Task<ObligationReminderScheduleDto?> HandleAsync(GetObligationReminderScheduleQuery request, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByObligationIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false);
        return schedule?.ToDto();
    }
}

internal sealed class RefreshObligationReminderTriggersAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RefreshObligationReminderTriggersCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RefreshObligationReminderTriggersCommand request, CancellationToken cancellationToken) =>
        ReminderAuthorization.EditorAsync<RefreshObligationReminderTriggersCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class RefreshObligationReminderTriggersCommandHandler(
    IObligationRepository obligations,
    IObligationReminderScheduleRepository schedules,
    IObligationReminderTriggerRepository triggers,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RefreshObligationReminderTriggersCommand, RefreshObligationReminderTriggersResultDto>
{
    public async Task<RefreshObligationReminderTriggersResultDto> HandleAsync(
        RefreshObligationReminderTriggersCommand request,
        CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByObligationIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("ObligationReminderSchedule", request.ObligationId);

        var obligation = await obligations.GetByIdForReminderRefreshAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        var (created, superseded) = await ObligationReminderTriggerRefresh.RefreshAsync(schedule, obligation, triggers, clock, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RefreshObligationReminderTriggersResultDto(created, superseded);
    }
}

internal sealed class RefreshAllObligationReminderTriggersCommandHandler(
    IObligationRepository obligations,
    IObligationReminderScheduleRepository schedules,
    IObligationReminderTriggerRepository triggers,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RefreshAllObligationReminderTriggersCommand, RefreshObligationReminderTriggersResultDto>
{
    public async Task<RefreshObligationReminderTriggersResultDto> HandleAsync(
        RefreshAllObligationReminderTriggersCommand request,
        CancellationToken cancellationToken)
    {
        var enabled = await schedules.ListEnabledAsync(request.BatchSize, cancellationToken).ConfigureAwait(false);
        var created = 0;
        var superseded = 0;

        foreach (var schedule in enabled)
        {
            var obligation = await obligations.GetByIdForReminderRefreshAsync(schedule.LedgerId, schedule.ObligationId, cancellationToken).ConfigureAwait(false);
            if (obligation is null)
                continue;

            var loaded = await schedules.GetByObligationIdForUpdateAsync(schedule.LedgerId, schedule.ObligationId, cancellationToken).ConfigureAwait(false);
            if (loaded is null)
                continue;

            var result = await ObligationReminderTriggerRefresh.RefreshAsync(loaded, obligation, triggers, clock, cancellationToken).ConfigureAwait(false);
            created += result.Created;
            superseded += result.Superseded;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RefreshObligationReminderTriggersResultDto(created, superseded);
    }
}

internal sealed class ProcessDueObligationReminderTriggersCommandHandler(
    IObligationReminderTriggerRepository triggers,
    INotificationOutboxRepository outbox,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ProcessDueObligationReminderTriggersCommand, ProcessDueReminderTriggersResultDto>
{
    public async Task<ProcessDueReminderTriggersResultDto> HandleAsync(
        ProcessDueObligationReminderTriggersCommand request,
        CancellationToken cancellationToken)
    {
        var due = await triggers.ListDueAsync(request.AsOfUtc, request.BatchSize, cancellationToken).ConfigureAwait(false);
        var enqueued = 0;

        foreach (var trigger in due)
        {
            var outboxId = Guid.CreateVersion7();
            var payload = JsonSerializer.Serialize(new
            {
                obligationId = trigger.ObligationId,
                dueAnchorId = trigger.DueAnchorId,
                dueOn = trigger.DueOn,
                daysBeforeDue = trigger.DaysBeforeDue,
                channel = trigger.Channel.ToString(),
            });

            var message = NotificationOutboxMessage.Enqueue(
                outboxId,
                trigger.LedgerId,
                trigger.Channel,
                "obligation.reminder.due",
                payload,
                deliveryId: outboxId,
                occurredAtUtc: clock.UtcNow);

            await outbox.AddAsync(message, cancellationToken).ConfigureAwait(false);
            trigger.MarkEnqueued(outboxId, clock.UtcNow);
            enqueued++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ProcessDueReminderTriggersResultDto(due.Count, enqueued);
    }
}