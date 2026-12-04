using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateSubscription;
using Janus.Application.Contracts.Obligations.Subscriptions;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;

namespace Janus.Application.Obligations;

internal static class SubscriptionAuthorization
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

internal sealed class CreateSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateSubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateSubscriptionCommand request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.EditorAsync<CreateSubscriptionCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateSubscriptionCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateSubscriptionCommand, SubscriptionDto>
{
    public async Task<SubscriptionDto> HandleAsync(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        var subscription = Obligation.CreateSubscription(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.ProviderName,
            request.BillingIntervalDays,
            request.DueOn,
            request.Amount,
            request.Memo);

        await obligations.AddAsync(subscription, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return subscription.ToSubscriptionDto();
    }
}

internal sealed class ListSubscriptionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListSubscriptionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListSubscriptionsQuery request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.ViewerAsync<ListSubscriptionsQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListSubscriptionsQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListSubscriptionsQuery, IReadOnlyList<SubscriptionDto>>
{
    public async Task<IReadOnlyList<SubscriptionDto>> HandleAsync(ListSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListSubscriptionsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToSubscriptionDto()).ToArray();
    }
}

internal sealed class GetSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetSubscriptionQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetSubscriptionQuery request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.ViewerAsync<GetSubscriptionQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetSubscriptionQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetSubscriptionQuery, SubscriptionDto>
{
    public async Task<SubscriptionDto> HandleAsync(GetSubscriptionQuery request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetSubscriptionByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return bill.ToSubscriptionDto();
    }
}

internal sealed class MarkSubscriptionBillingDueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkSubscriptionBillingDueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkSubscriptionBillingDueCommand request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.EditorAsync<MarkSubscriptionBillingDueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkSubscriptionBillingDueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkSubscriptionBillingDueCommand, SubscriptionDto>
{
    public async Task<SubscriptionDto> HandleAsync(MarkSubscriptionBillingDueCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetSubscriptionByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.MarkSubscriptionBillingDue();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToSubscriptionDto();
    }
}

internal sealed class MarkSubscriptionOverdueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkSubscriptionOverdueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkSubscriptionOverdueCommand request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.EditorAsync<MarkSubscriptionOverdueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkSubscriptionOverdueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkSubscriptionOverdueCommand, SubscriptionDto>
{
    public async Task<SubscriptionDto> HandleAsync(MarkSubscriptionOverdueCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetSubscriptionByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.MarkSubscriptionOverdue();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToSubscriptionDto();
    }
}

internal sealed class CancelSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CancelSubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CancelSubscriptionCommand request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.EditorAsync<CancelSubscriptionCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CancelSubscriptionCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CancelSubscriptionCommand, SubscriptionDto>
{
    public async Task<SubscriptionDto> HandleAsync(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetSubscriptionByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.CancelSubscription();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToSubscriptionDto();
    }
}

internal sealed class PaySubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PaySubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PaySubscriptionCommand request, CancellationToken cancellationToken) =>
        SubscriptionAuthorization.EditorAsync<PaySubscriptionCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class PaySubscriptionCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PaySubscriptionCommand, PayObligationResultDto>
{
    public async Task<PayObligationResultDto> HandleAsync(PaySubscriptionCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.PaidOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetSubscriptionByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        var details = obligation.Subscription ?? throw new InvalidOperationException("Missing subscription details.");

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, obligation.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", obligation.ObligationAccountId);
        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);

        var bundle = PayableObligationSettlement.Build(
            request.LedgerId, obligationAccount, liquid, details.Amount, obligation.CurrencyCode, request.PaidOn, request.Memo);

        obligation.PaySubscription(request.PaidOn, bundle.Entry.Id, bundle.Facade.Id);

        await journalEntries.AddAsync(bundle.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(bundle.Facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PayObligationResultDto(
            obligation.Id,
            bundle.Facade.Id,
            bundle.Entry.Id,
            (byte)obligation.Subscription!.Status,
            details.Amount,
            obligation.CurrencyCode);
    }
}