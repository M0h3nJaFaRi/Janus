using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateInsurancePolicy;
using Janus.Application.Contracts.Obligations.InsurancePolicies;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;

namespace Janus.Application.Obligations;

internal static class InsurancePolicyAuthorization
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

internal sealed class CreateInsurancePolicyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateInsurancePolicyCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateInsurancePolicyCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<CreateInsurancePolicyCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateInsurancePolicyCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateInsurancePolicyCommand, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(CreateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        var policy = Obligation.CreateInsurancePolicy(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.InsurerName,
            request.PolicyNumber,
            request.CoverageEndsOn,
            request.PremiumDueOn,
            request.PremiumAmount,
            request.Memo);

        await obligations.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class ListInsurancePoliciesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListInsurancePoliciesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListInsurancePoliciesQuery request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.ViewerAsync<ListInsurancePoliciesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListInsurancePoliciesQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListInsurancePoliciesQuery, IReadOnlyList<InsurancePolicyDto>>
{
    public async Task<IReadOnlyList<InsurancePolicyDto>> HandleAsync(ListInsurancePoliciesQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListInsurancePoliciesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToInsurancePolicyDto()).ToArray();
    }
}

internal sealed class GetInsurancePolicyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetInsurancePolicyQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetInsurancePolicyQuery request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.ViewerAsync<GetInsurancePolicyQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetInsurancePolicyQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetInsurancePolicyQuery, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(GetInsurancePolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await obligations.GetInsurancePolicyByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class MarkInsurancePremiumDueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkInsurancePremiumDueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkInsurancePremiumDueCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<MarkInsurancePremiumDueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkInsurancePremiumDueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkInsurancePremiumDueCommand, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(MarkInsurancePremiumDueCommand request, CancellationToken cancellationToken)
    {
        var policy = await obligations.GetInsurancePolicyByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        policy.MarkInsurancePremiumDue();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class LapseInsurancePolicyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<LapseInsurancePolicyCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(LapseInsurancePolicyCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<LapseInsurancePolicyCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class LapseInsurancePolicyCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<LapseInsurancePolicyCommand, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(LapseInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await obligations.GetInsurancePolicyByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        policy.LapseInsurancePolicy(request.LapsedOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class ExpireInsurancePolicyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ExpireInsurancePolicyCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ExpireInsurancePolicyCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<ExpireInsurancePolicyCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ExpireInsurancePolicyCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ExpireInsurancePolicyCommand, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(ExpireInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await obligations.GetInsurancePolicyByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        policy.ExpireInsurancePolicy(request.ExpiredOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class CancelInsurancePolicyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CancelInsurancePolicyCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CancelInsurancePolicyCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<CancelInsurancePolicyCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CancelInsurancePolicyCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CancelInsurancePolicyCommand, InsurancePolicyDto>
{
    public async Task<InsurancePolicyDto> HandleAsync(CancelInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await obligations.GetInsurancePolicyByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        policy.CancelInsurancePolicy();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return policy.ToInsurancePolicyDto();
    }
}

internal sealed class PayInsurancePremiumAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PayInsurancePremiumCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PayInsurancePremiumCommand request, CancellationToken cancellationToken) =>
        InsurancePolicyAuthorization.EditorAsync<PayInsurancePremiumCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class PayInsurancePremiumCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PayInsurancePremiumCommand, PayObligationResultDto>
{
    public async Task<PayObligationResultDto> HandleAsync(PayInsurancePremiumCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.PaidOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetInsurancePolicyByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        var details = obligation.InsurancePolicy ?? throw new InvalidOperationException("Missing insurance policy details.");

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, obligation.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", obligation.ObligationAccountId);
        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);

        var bundle = PayableObligationSettlement.Build(
            request.LedgerId, obligationAccount, liquid, details.PremiumAmount, obligation.CurrencyCode, request.PaidOn, request.Memo);

        obligation.PayInsurancePremium(request.PaidOn, bundle.Entry.Id, bundle.Facade.Id);

        await journalEntries.AddAsync(bundle.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(bundle.Facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PayObligationResultDto(
            obligation.Id,
            bundle.Facade.Id,
            bundle.Entry.Id,
            (byte)obligation.InsurancePolicy!.Status,
            details.PremiumAmount,
            obligation.CurrencyCode);
    }
}