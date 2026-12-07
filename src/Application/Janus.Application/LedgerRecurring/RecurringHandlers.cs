using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;
namespace Janus.Application.LedgerRecurring;

internal sealed class ListLedgerRecurringRulesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerRecurringRulesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerRecurringRulesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerRecurringRulesQueryHandler(ILedgerRecurringRuleRepository rules)
    : IQueryHandler<ListLedgerRecurringRulesQuery, IReadOnlyList<LedgerRecurringRuleDto>>
{
    public async Task<IReadOnlyList<LedgerRecurringRuleDto>> HandleAsync(ListLedgerRecurringRulesQuery request, CancellationToken cancellationToken)
    {
        var list = await rules.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(r => r.ToDto()).ToArray();
    }
}

internal sealed class GetLedgerRecurringRuleQueryHandler(ILedgerRecurringRuleRepository rules)
    : IQueryHandler<GetLedgerRecurringRuleQuery, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(GetLedgerRecurringRuleQuery request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);
        return rule.ToDto();
    }
}

internal sealed class ListLedgerRecurringOccurrencesQueryHandler(ILedgerRecurringOccurrenceRepository occurrences)
    : IQueryHandler<ListLedgerRecurringOccurrencesQuery, IReadOnlyList<LedgerRecurringOccurrenceDto>>
{
    public async Task<IReadOnlyList<LedgerRecurringOccurrenceDto>> HandleAsync(
        ListLedgerRecurringOccurrencesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await occurrences.ListForRuleAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToDto()).ToArray();
    }
}

internal sealed class CreateLedgerRecurringRuleCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    ITransactionCategoryRepository categories,
    ILedgerRecurringRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerRecurringRuleCommand, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(CreateLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        _ = await accounts.GetByIdAsync(request.LedgerId, request.PrimaryAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.PrimaryAccountId);
        _ = await accounts.GetByIdAsync(request.LedgerId, request.CounterAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.CounterAccountId);

        if (request.CategoryId is { } categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var rule = LedgerRecurringRule.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.TransactionKind.ToDomain(),
            request.Amount,
            ledger.BaseCurrencyCode,
            request.PrimaryAccountId,
            request.CounterAccountId,
            request.Memo,
            request.CategoryId,
            request.ExchangeRate,
            request.ScheduleStartOn,
            request.ScheduleEndOn,
            request.Frequency.ToDomain(),
            request.Interval,
            request.DayOfWeek,
            request.DayOfMonth,
            request.MonthOfYear);

        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rule.ToDto();
    }
}

internal sealed class UpdateLedgerRecurringRuleCommandHandler(
    ILedgerRecurringRuleRepository rules,
    ITransactionCategoryRepository categories,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerRecurringRuleCommand, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(UpdateLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdForUpdateAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);

        if (request.CategoryId is { } categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var incoming = LedgerRecurringRule.Create(
            rule.Id,
            rule.LedgerId,
            request.Name,
            rule.TransactionKind,
            request.Amount,
            rule.CurrencyCode,
            rule.PrimaryAccountId,
            rule.CounterAccountId,
            request.Memo,
            request.CategoryId,
            request.ExchangeRate,
            request.ScheduleStartOn,
            request.ScheduleEndOn,
            request.Frequency.ToDomain(),
            request.Interval,
            request.DayOfWeek,
            request.DayOfMonth,
            request.MonthOfYear);
        rule.Update(incoming);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rule.ToDto();
    }
}

internal sealed class PauseLedgerRecurringRuleCommandHandler(
    ILedgerRecurringRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PauseLedgerRecurringRuleCommand, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(PauseLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdForUpdateAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);
        rule.Pause();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rule.ToDto();
    }
}

internal sealed class ResumeLedgerRecurringRuleCommandHandler(
    ILedgerRecurringRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ResumeLedgerRecurringRuleCommand, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(ResumeLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdForUpdateAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);
        rule.Resume();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rule.ToDto();
    }
}

internal sealed class EndLedgerRecurringRuleCommandHandler(
    ILedgerRecurringRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<EndLedgerRecurringRuleCommand, LedgerRecurringRuleDto>
{
    public async Task<LedgerRecurringRuleDto> HandleAsync(EndLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdForUpdateAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);
        rule.End();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rule.ToDto();
    }
}

internal sealed class DeleteLedgerRecurringRuleCommandHandler(
    ILedgerRecurringRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DeleteLedgerRecurringRuleCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteLedgerRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdForUpdateAsync(request.LedgerId, request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringRule", request.RuleId);
        rule.Delete();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

internal sealed class SkipLedgerRecurringOccurrenceCommandHandler(
    ILedgerRecurringOccurrenceRepository occurrences,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<SkipLedgerRecurringOccurrenceCommand, LedgerRecurringOccurrenceDto>
{
    public async Task<LedgerRecurringOccurrenceDto> HandleAsync(SkipLedgerRecurringOccurrenceCommand request, CancellationToken cancellationToken)
    {
        var occurrence = await occurrences.GetByIdForUpdateAsync(request.LedgerId, request.OccurrenceId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringOccurrence", request.OccurrenceId);
        occurrence.Skip();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return occurrence.ToDto();
    }
}

internal sealed class EditLedgerRecurringOccurrenceCommandHandler(
    ILedgerRecurringOccurrenceRepository occurrences,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<EditLedgerRecurringOccurrenceCommand, LedgerRecurringOccurrenceDto>
{
    public async Task<LedgerRecurringOccurrenceDto> HandleAsync(EditLedgerRecurringOccurrenceCommand request, CancellationToken cancellationToken)
    {
        var occurrence = await occurrences.GetByIdForUpdateAsync(request.LedgerId, request.OccurrenceId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerRecurringOccurrence", request.OccurrenceId);
        occurrence.ApplyOverrides(request.AmountOverride, request.OccurredOnOverride, request.MemoOverride);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return occurrence.ToDto();
    }
}

internal sealed class MaterializeDueRecurringTransactionsCommandHandler(
    ILedgerRecurringRuleRepository rules,
    ILedgerRecurringOccurrenceRepository occurrences,
    MonthLockPostingGuard monthLock,
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    ITransactionCategoryRepository categories,
    ILedgerTransactionClassificationRepository classification,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MaterializeDueRecurringTransactionsCommand, MaterializeDueRecurringTransactionsResultDto>
{
    public async Task<MaterializeDueRecurringTransactionsResultDto> HandleAsync(
        MaterializeDueRecurringTransactionsCommand request,
        CancellationToken cancellationToken)
    {
        var activeRules = await rules.ListActiveForMaterializationAsync(cancellationToken).ConfigureAwait(false);
        var scheduled = 0;

        foreach (var rule in activeRules)
        {
            var dates = RecurringScheduleEnumerator.Enumerate(
                rule.Frequency,
                rule.Interval,
                rule.ScheduleStartOn,
                rule.ScheduleEndOn,
                rule.DayOfWeek,
                rule.DayOfMonth,
                rule.MonthOfYear,
                inclusiveFrom: rule.ScheduleStartOn,
                inclusiveThrough: request.AsOfDate);

            foreach (var date in dates)
            {
                var occurrenceId = LedgerRecurringOccurrenceIds.Create(rule.Id, date);
                var pending = LedgerRecurringOccurrence.CreatePending(occurrenceId, rule.LedgerId, rule.Id, date);
                if (await occurrences.TryAddPendingAsync(pending, cancellationToken).ConfigureAwait(false))
                    scheduled++;
            }
        }

        var due = await occurrences.ListDuePendingAsync(request.AsOfDate, cancellationToken).ConfigureAwait(false);
        var posted = 0;

        foreach (var occurrence in due)
        {
            var tracked = await occurrences.GetByIdForUpdateAsync(occurrence.LedgerId, occurrence.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is null || tracked.Status != LedgerRecurringOccurrenceStatus.Pending)
                continue;

            var rule = await rules.GetByIdAsync(occurrence.LedgerId, occurrence.RuleId, cancellationToken).ConfigureAwait(false);
            if (rule is null || rule.Status != LedgerRecurringRuleStatus.Active)
                continue;

            await RecurringOccurrencePoster.PostAsync(
                rule,
                tracked,
                monthLock,
                ledgers,
                accounts,
                journalEntries,
                transactions,
                categories,
                classification,
                unitOfWork,
                cancellationToken).ConfigureAwait(false);
            posted++;
        }

        return new MaterializeDueRecurringTransactionsResultDto(activeRules.Count, scheduled, posted, OccurrencesSkipped: 0);
    }
}