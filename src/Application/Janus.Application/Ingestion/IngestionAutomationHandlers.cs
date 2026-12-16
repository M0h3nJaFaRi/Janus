using System.Text.Json;
using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Ingestion.Automation;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion;

internal static class IngestionAutomationAuthorization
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
            currentUser,
            members,
            ledgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class RefreshRecurringSuggestionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RefreshRecurringSuggestionsCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RefreshRecurringSuggestionsCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<RefreshRecurringSuggestionsCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class RefreshRecurringSuggestionsCommandHandler(
    ILedgerTransactionRepository transactions,
    IIngestionRecurringSuggestionRepository suggestions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RefreshRecurringSuggestionsCommand, IReadOnlyList<RecurringSuggestionDto>>
{
    public async Task<IReadOnlyList<RecurringSuggestionDto>> HandleAsync(
        RefreshRecurringSuggestionsCommand request,
        CancellationToken cancellationToken)
    {
        var rows = await transactions.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var slices = rows.Select(t => new RecurringTransactionPatternDetector.TransactionSlice(
            t.Id,
            t.OccurredOn,
            t.Amount,
            t.Kind,
            t.PrimaryAccountId,
            t.CounterAccountId,
            t.Memo)).ToList();

        var drafts = RecurringTransactionPatternDetector.Detect(
            slices,
            amountToleranceRatio: request.AmountToleranceRatio);

        var result = new List<RecurringSuggestionDto>();

        foreach (var draft in drafts)
        {
            var existing = await suggestions.GetByPatternKeyAsync(request.LedgerId, draft.PatternKey, cancellationToken).ConfigureAwait(false);
            if (existing is null)
            {
                var currency = rows.First(r => r.PrimaryAccountId == draft.PrimaryAccountId).CurrencyCode;
                var created = IngestionRecurringSuggestion.Create(
                    Guid.CreateVersion7(),
                    request.LedgerId,
                    draft.PatternKey,
                    draft.Kind,
                    draft.PrimaryAccountId,
                    draft.CounterAccountId,
                    draft.Memo,
                    draft.TypicalAmount,
                    currency,
                    draft.CadenceDays,
                    draft.OccurrenceCount,
                    draft.LastOccurredOn,
                    draft.NextPredictedOn,
                    request.AmountToleranceRatio);
                await suggestions.AddAsync(created, cancellationToken).ConfigureAwait(false);
                result.Add(IngestionAutomationMapper.ToDto(created));
            }
            else if (existing.Status == RecurringSuggestionStatus.Pending)
            {
                existing.Refresh(
                    draft.TypicalAmount,
                    draft.CadenceDays,
                    draft.OccurrenceCount,
                    draft.LastOccurredOn,
                    draft.NextPredictedOn);
                result.Add(IngestionAutomationMapper.ToDto(existing));
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}

internal sealed class DismissRecurringSuggestionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DismissRecurringSuggestionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DismissRecurringSuggestionCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<DismissRecurringSuggestionCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class DismissRecurringSuggestionCommandHandler(
    IIngestionRecurringSuggestionRepository suggestions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DismissRecurringSuggestionCommand, RecurringSuggestionDto>
{
    public async Task<RecurringSuggestionDto> HandleAsync(DismissRecurringSuggestionCommand request, CancellationToken cancellationToken)
    {
        var row = await suggestions.GetByIdForUpdateAsync(request.LedgerId, request.SuggestionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("IngestionRecurringSuggestion", request.SuggestionId);

        row.Dismiss();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IngestionAutomationMapper.ToDto(row);
    }
}

internal sealed class ListRecurringSuggestionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListRecurringSuggestionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListRecurringSuggestionsQuery request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.ViewerAsync<ListRecurringSuggestionsQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListRecurringSuggestionsQueryHandler(IIngestionRecurringSuggestionRepository suggestions)
    : IQueryHandler<ListRecurringSuggestionsQuery, IReadOnlyList<RecurringSuggestionDto>>
{
    public async Task<IReadOnlyList<RecurringSuggestionDto>> HandleAsync(ListRecurringSuggestionsQuery request, CancellationToken cancellationToken)
    {
        var rows = await suggestions.ListPendingAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(IngestionAutomationMapper.ToDto).ToList();
    }
}

internal sealed class OpenReconciliationSessionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<OpenReconciliationSessionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(OpenReconciliationSessionCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<OpenReconciliationSessionCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class OpenReconciliationSessionCommandHandler(
    ILedgerRepository ledgers,
    IReconciliationSessionRepository sessions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<OpenReconciliationSessionCommand, ReconciliationSessionDto>
{
    public async Task<ReconciliationSessionDto> HandleAsync(OpenReconciliationSessionCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var session = ReconciliationSession.Open(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.LiquidAccountId,
            request.StatementEndingOn,
            request.StatementEndingBalance,
            request.CurrencyCode);

        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return IngestionAutomationMapper.ToDto(session, clearedLedgerBalance: 0m, difference: request.StatementEndingBalance);
    }
}

internal sealed class MarkReconciliationClearedAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkReconciliationClearedCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkReconciliationClearedCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<MarkReconciliationClearedCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkReconciliationClearedCommandHandler(
    IReconciliationSessionRepository sessions,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkReconciliationClearedCommand, ReconciliationSessionDto>
{
    public async Task<ReconciliationSessionDto> HandleAsync(MarkReconciliationClearedCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdForUpdateAsync(request.LedgerId, request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("ReconciliationSession", request.SessionId);

        _ = await transactions.GetByIdAsync(request.LedgerId, request.LedgerTransactionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerTransaction", request.LedgerTransactionId);

        session.MarkCleared(Guid.CreateVersion7(), request.LedgerTransactionId, request.ClearedOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return await ReconciliationReportBuilder.BuildAsync(request.LedgerId, session, transactions, cancellationToken).ConfigureAwait(false);
    }
}

internal sealed class GetReconciliationSessionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetReconciliationSessionQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetReconciliationSessionQuery request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.ViewerAsync<GetReconciliationSessionQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetReconciliationSessionQueryHandler(
    IReconciliationSessionRepository sessions,
    ILedgerTransactionRepository transactions) : IQueryHandler<GetReconciliationSessionQuery, ReconciliationSessionDto>
{
    public async Task<ReconciliationSessionDto> HandleAsync(GetReconciliationSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.LedgerId, request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("ReconciliationSession", request.SessionId);

        return await ReconciliationReportBuilder.BuildAsync(request.LedgerId, session, transactions, cancellationToken).ConfigureAwait(false);
    }
}

internal static class ReconciliationReportBuilder
{
    public static async Task<ReconciliationSessionDto> BuildAsync(
        Guid ledgerId,
        ReconciliationSession session,
        ILedgerTransactionRepository transactions,
        CancellationToken cancellationToken)
    {
        var accountRows = await transactions.ListForPrimaryAccountThroughAsync(
            ledgerId,
            session.LiquidAccountId,
            session.StatementEndingOn,
            cancellationToken).ConfigureAwait(false);

        var signedMap = accountRows.ToDictionary(
            t => t.Id,
            t => IngestionAnomalyDetector.SignedAmountForLiquidAccount(t.Kind, t.Amount));

        var cleared = session.ComputeClearedBalance(signedMap);
        var difference = session.ComputeDifference(cleared);
        return IngestionAutomationMapper.ToDto(session, cleared, difference);
    }
}

internal sealed class ScanIngestionAnomaliesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ScanIngestionAnomaliesCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ScanIngestionAnomaliesCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<ScanIngestionAnomaliesCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ScanIngestionAnomaliesCommandHandler(
    ILedgerTransactionRepository transactions,
    IIngestionAnomalyFlagRepository flags,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ScanIngestionAnomaliesCommand, IReadOnlyList<AnomalyFlagDto>>
{
    public async Task<IReadOnlyList<AnomalyFlagDto>> HandleAsync(ScanIngestionAnomaliesCommand request, CancellationToken cancellationToken)
    {
        var rows = await transactions.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        var txnObservations = rows.Select(r => new IngestionAnomalyDetector.AmountObservation(
            r.Id, null, r.Amount, r.OccurredOn)).ToList();

        var categoryObservations = new List<IngestionAnomalyDetector.AmountObservation>();
        foreach (var row in rows.Where(r => r.CategorySplits.Count > 0))
        {
            foreach (var split in row.CategorySplits)
            {
                categoryObservations.Add(new IngestionAnomalyDetector.AmountObservation(
                    row.Id,
                    split.CategoryId,
                    split.Amount,
                    row.OccurredOn));
            }
        }

        var duplicates = IngestionAnomalyDetector.FindDuplicates(txnObservations, request.DuplicateWindowDays);
        var amountAnomalies = IngestionAnomalyDetector.FindCategoryAmountAnomalies(categoryObservations);

        var detectedAt = clock.UtcNow;
        var created = new List<AnomalyFlagDto>();

        foreach (var dup in duplicates)
        {
            var exists = await flags.GetOpenDuplicateAsync(request.LedgerId, dup.TransactionId, dup.OtherTransactionId, cancellationToken).ConfigureAwait(false);
            if (exists is not null)
                continue;

            var flag = IngestionAnomalyFlag.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                AnomalyFlagKind.DuplicateTransaction,
                dup.TransactionId,
                dup.OtherTransactionId,
                null,
                JsonSerializer.Serialize(dup),
                detectedAt);

            await flags.AddAsync(flag, cancellationToken).ConfigureAwait(false);
            created.Add(IngestionAutomationMapper.ToDto(flag));
        }

        foreach (var anomaly in amountAnomalies)
        {
            var exists = await flags.GetOpenCategoryAnomalyAsync(request.LedgerId, anomaly.TransactionId, cancellationToken).ConfigureAwait(false);
            if (exists is not null)
                continue;

            var flag = IngestionAnomalyFlag.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                AnomalyFlagKind.CategoryAmount,
                anomaly.TransactionId,
                null,
                anomaly.CategoryId,
                JsonSerializer.Serialize(anomaly),
                detectedAt);

            await flags.AddAsync(flag, cancellationToken).ConfigureAwait(false);
            created.Add(IngestionAutomationMapper.ToDto(flag));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }
}

internal sealed class DismissAnomalyFlagAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DismissAnomalyFlagCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DismissAnomalyFlagCommand request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.EditorAsync<DismissAnomalyFlagCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class DismissAnomalyFlagCommandHandler(
    IIngestionAnomalyFlagRepository flags,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DismissAnomalyFlagCommand, AnomalyFlagDto>
{
    public async Task<AnomalyFlagDto> HandleAsync(DismissAnomalyFlagCommand request, CancellationToken cancellationToken)
    {
        var flag = await flags.GetByIdForUpdateAsync(request.LedgerId, request.FlagId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("IngestionAnomalyFlag", request.FlagId);

        flag.Dismiss();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IngestionAutomationMapper.ToDto(flag);
    }
}

internal sealed class ListAnomalyFlagsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListAnomalyFlagsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListAnomalyFlagsQuery request, CancellationToken cancellationToken) =>
        IngestionAutomationAuthorization.ViewerAsync<ListAnomalyFlagsQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListAnomalyFlagsQueryHandler(IIngestionAnomalyFlagRepository flags)
    : IQueryHandler<ListAnomalyFlagsQuery, IReadOnlyList<AnomalyFlagDto>>
{
    public async Task<IReadOnlyList<AnomalyFlagDto>> HandleAsync(ListAnomalyFlagsQuery request, CancellationToken cancellationToken)
    {
        var rows = await flags.ListOpenAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(IngestionAutomationMapper.ToDto).ToList();
    }
}