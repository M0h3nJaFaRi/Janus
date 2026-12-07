using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.LedgerCredit;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using LedgerTransactionDto = Janus.Application.Contracts.LedgerTransactions.LedgerTransactionDto;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerCredit;

internal sealed class ListLedgerLiabilityProfilesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerLiabilityProfilesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerLiabilityProfilesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerLiabilityProfilesQueryHandler(ILedgerLiabilityProfileRepository profiles)
    : IQueryHandler<ListLedgerLiabilityProfilesQuery, IReadOnlyList<LedgerLiabilityProfileDto>>
{
    public async Task<IReadOnlyList<LedgerLiabilityProfileDto>> HandleAsync(
        ListLedgerLiabilityProfilesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await profiles.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(p => p.ToDto()).ToArray();
    }
}

internal sealed class CreateLedgerLiabilityProfileAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerLiabilityProfileCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerLiabilityProfileCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateLedgerLiabilityProfileCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IBudgetEnvelopeRepository envelopes,
    ITransactionCategoryRepository categories,
    ILedgerLiabilityProfileRepository profiles,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerLiabilityProfileCommand, LedgerLiabilityProfileDto>
{
    public async Task<LedgerLiabilityProfileDto> HandleAsync(CreateLedgerLiabilityProfileCommand request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var account = await accounts.GetByIdAsync(request.LedgerId, request.AccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.AccountId);

        if (account.Type != AccountType.Liability || account.LiabilityKind is null)
            throw new InvalidOperationException("Account must be a classified liability (LED-12).");

        if (await profiles.GetByAccountIdAsync(request.LedgerId, request.AccountId, cancellationToken).ConfigureAwait(false) is not null)
            throw new InvalidOperationException("A liability profile already exists for this account.");

        if (request.PaymentReserveEnvelopeId is Guid envelopeId)
        {
            _ = await envelopes.GetByIdAsync(request.LedgerId, envelopeId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("BudgetEnvelope", envelopeId);
        }

        if (request.FeesInterestCategoryId is Guid categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var profile = LedgerLiabilityProfile.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.AccountId,
            (LiabilityAccountKind)request.Kind,
            request.PaymentReserveEnvelopeId,
            request.FeesInterestCategoryId);

        await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return profile.ToDto();
    }
}

internal sealed class UpdateLedgerLiabilityProfileAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerLiabilityProfileCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerLiabilityProfileCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateLedgerLiabilityProfileCommandHandler(
    IBudgetEnvelopeRepository envelopes,
    ITransactionCategoryRepository categories,
    ILedgerLiabilityProfileRepository profiles,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateLedgerLiabilityProfileCommand, LedgerLiabilityProfileDto>
{
    public async Task<LedgerLiabilityProfileDto> HandleAsync(UpdateLedgerLiabilityProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(request.LedgerId, request.ProfileId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerLiabilityProfile", request.ProfileId);

        if (request.PaymentReserveEnvelopeId is Guid envelopeId)
        {
            _ = await envelopes.GetByIdAsync(request.LedgerId, envelopeId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("BudgetEnvelope", envelopeId);
        }

        if (request.FeesInterestCategoryId is Guid categoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);
        }

        var incoming = LedgerLiabilityProfile.Create(
            profile.Id,
            profile.LedgerId,
            profile.AccountId,
            profile.Kind,
            request.PaymentReserveEnvelopeId,
            request.FeesInterestCategoryId);
        profile.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return profile.ToDto();
    }
}

internal sealed class RecordCreditPurchaseAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RecordCreditPurchaseCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RecordCreditPurchaseCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordCreditPurchaseCommandHandler(
    MonthLockPostingGuard monthLock,
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    ILedgerLiabilityProfileRepository profiles,
    IBudgetPeriodRepository periods,
    IBudgetEnvelopeFundingRepository funding,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    ITransactionCategoryRepository categories,
    ILedgerTransactionClassificationRepository classification,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordCreditPurchaseCommand, CreditPurchaseResultDto>
{
    public async Task<CreditPurchaseResultDto> HandleAsync(RecordCreditPurchaseCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var liability = await accounts.GetByIdAsync(request.LedgerId, request.LiabilityAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiabilityAccountId);
        var expense = await accounts.GetByIdAsync(request.LedgerId, request.ExpenseAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ExpenseAccountId);

        var profile = await profiles.GetByAccountIdAsync(request.LedgerId, request.LiabilityAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Create a liability profile for this account before posting credit purchases.");

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = CreditLedgerPosting.PostCreditPurchase(
            journalId,
            request.LedgerId,
            liability,
            expense,
            request.Amount,
            request.CurrencyCode,
            request.OccurredOn,
            request.Memo,
            actor: null,
            atUtc: at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.OccurredOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);

        var categoryId = request.CategoryId;
        if (categoryId is not null)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, categoryId.Value, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId.Value);

            TransactionSplitRules.EnsureSplitsSumToTotal(request.Amount, [request.Amount]);
            var split = LedgerTransactionCategorySplit.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                facade.Id,
                categoryId.Value,
                request.Amount);
            await classification.ReplaceSplitsAsync(request.LedgerId, facade.Id, [split], cancellationToken).ConfigureAwait(false);
        }

        decimal? reserveAssigned = null;
        if (profile.PaymentReserveEnvelopeId is Guid envelopeId)
        {
            var period = await periods.GetContainingDateAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);
            if (period is not null)
            {
                var existingFunding = await funding.GetForPeriodAndEnvelopeForUpdateAsync(
                    request.LedgerId, period.Id, envelopeId, cancellationToken).ConfigureAwait(false);

                if (existingFunding is null)
                {
                    var next = CreditPaymentReserveAllocator.ComputeNextAssignedAmount(0m, request.Amount);
                    var row = BudgetEnvelopeFunding.Create(
                        Guid.CreateVersion7(),
                        request.LedgerId,
                        period.Id,
                        envelopeId,
                        next,
                        ledger.BaseCurrencyCode);
                    await funding.AddAsync(row, cancellationToken).ConfigureAwait(false);
                    reserveAssigned = next;
                }
                else
                {
                    var next = CreditPaymentReserveAllocator.ComputeNextAssignedAmount(existingFunding.AssignedAmount, request.Amount);
                    var fundingIncoming = BudgetEnvelopeFunding.Create(
                        existingFunding.Id,
                        existingFunding.LedgerId,
                        existingFunding.BudgetPeriodId,
                        existingFunding.BudgetEnvelopeId,
                        next,
                        existingFunding.CurrencyCode);
                    existingFunding.Update(fundingIncoming);
                    reserveAssigned = next;
                }
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new CreditPurchaseResultDto(
            facade.Id,
            facade.Amount,
            facade.CurrencyCode,
            profile.PaymentReserveEnvelopeId,
            reserveAssigned);
    }
}

internal sealed class RecordCreditFeeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RecordCreditFeeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RecordCreditFeeCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordCreditFeeCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    ILedgerLiabilityProfileRepository profiles,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    ITransactionCategoryRepository categories,
    ILedgerTransactionClassificationRepository classification,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordCreditFeeCommand, LedgerTransactionDto>
{
    public async Task<LedgerTransactionDto> HandleAsync(RecordCreditFeeCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

        var liability = await accounts.GetByIdAsync(request.LedgerId, request.LiabilityAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiabilityAccountId);
        var expense = await accounts.GetByIdAsync(request.LedgerId, request.ExpenseAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ExpenseAccountId);

        var profile = await profiles.GetByAccountIdAsync(request.LedgerId, request.LiabilityAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Create a liability profile for this account before posting fees.");

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = CreditLedgerPosting.PostCreditPurchase(
            journalId,
            request.LedgerId,
            liability,
            expense,
            request.Amount,
            request.CurrencyCode,
            request.OccurredOn,
            request.Memo,
            actor: null,
            atUtc: at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.OccurredOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);

        if (profile.FeesInterestCategoryId is Guid feeCategoryId)
        {
            _ = await categories.GetByIdAsync(request.LedgerId, feeCategoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", feeCategoryId);

            TransactionSplitRules.EnsureSplitsSumToTotal(request.Amount, [request.Amount]);
            var split = LedgerTransactionCategorySplit.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                facade.Id,
                feeCategoryId,
                request.Amount);
            await classification.ReplaceSplitsAsync(request.LedgerId, facade.Id, [split], cancellationToken).ConfigureAwait(false);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return facade.ToDto();
    }
}

internal sealed class RecordLiabilityPaymentAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RecordLiabilityPaymentCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RecordLiabilityPaymentCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordLiabilityPaymentCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordLiabilityPaymentCommand, LedgerTransactionDto>
{
    public async Task<LedgerTransactionDto> HandleAsync(RecordLiabilityPaymentCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);
        var liability = await accounts.GetByIdAsync(request.LedgerId, request.LiabilityAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiabilityAccountId);

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = CreditLedgerPosting.PostLiabilityPayment(
            journalId,
            request.LedgerId,
            liquid,
            liability,
            request.Amount,
            request.CurrencyCode,
            request.OccurredOn,
            request.Memo,
            actor: null,
            atUtc: at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.OccurredOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return facade.ToDto();
    }
}