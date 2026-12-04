using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.BankGuarantees;
using Janus.Application.Contracts.Obligations.CreateBankGuarantee;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;

namespace Janus.Application.Obligations;

internal static class BankGuaranteeAuthorization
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

internal sealed class CreateBankGuaranteeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBankGuaranteeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBankGuaranteeCommand request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.EditorAsync<CreateBankGuaranteeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateBankGuaranteeCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBankGuaranteeCommand, BankGuaranteeDto>
{
    public async Task<BankGuaranteeDto> HandleAsync(CreateBankGuaranteeCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        var guarantee = Obligation.CreateBankGuarantee(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.Amount,
            request.BeneficiaryName,
            request.IssuingBankName,
            request.ExpiresOn,
            request.CollateralMemo,
            request.Memo);

        await obligations.AddAsync(guarantee, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return guarantee.ToBankGuaranteeDto();
    }
}

internal sealed class ListBankGuaranteesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBankGuaranteesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBankGuaranteesQuery request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.ViewerAsync<ListBankGuaranteesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListBankGuaranteesQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListBankGuaranteesQuery, IReadOnlyList<BankGuaranteeDto>>
{
    public async Task<IReadOnlyList<BankGuaranteeDto>> HandleAsync(ListBankGuaranteesQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListBankGuaranteesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToBankGuaranteeDto()).ToArray();
    }
}

internal sealed class GetBankGuaranteeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBankGuaranteeQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBankGuaranteeQuery request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.ViewerAsync<GetBankGuaranteeQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetBankGuaranteeQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetBankGuaranteeQuery, BankGuaranteeDto>
{
    public async Task<BankGuaranteeDto> HandleAsync(GetBankGuaranteeQuery request, CancellationToken cancellationToken)
    {
        var guarantee = await obligations.GetBankGuaranteeByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return guarantee.ToBankGuaranteeDto();
    }
}

internal sealed class ActivateBankGuaranteeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ActivateBankGuaranteeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ActivateBankGuaranteeCommand request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.EditorAsync<ActivateBankGuaranteeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ActivateBankGuaranteeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ActivateBankGuaranteeCommand, BankGuaranteeDto>
{
    public async Task<BankGuaranteeDto> HandleAsync(ActivateBankGuaranteeCommand request, CancellationToken cancellationToken)
    {
        var guarantee = await obligations.GetBankGuaranteeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        guarantee.ActivateBankGuarantee();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return guarantee.ToBankGuaranteeDto();
    }
}

internal sealed class ExpireBankGuaranteeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ExpireBankGuaranteeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ExpireBankGuaranteeCommand request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.EditorAsync<ExpireBankGuaranteeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ExpireBankGuaranteeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ExpireBankGuaranteeCommand, BankGuaranteeDto>
{
    public async Task<BankGuaranteeDto> HandleAsync(ExpireBankGuaranteeCommand request, CancellationToken cancellationToken)
    {
        var guarantee = await obligations.GetBankGuaranteeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        guarantee.ExpireBankGuarantee(request.ExpiredOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return guarantee.ToBankGuaranteeDto();
    }
}

internal sealed class ReleaseBankGuaranteeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ReleaseBankGuaranteeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ReleaseBankGuaranteeCommand request, CancellationToken cancellationToken) =>
        BankGuaranteeAuthorization.EditorAsync<ReleaseBankGuaranteeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ReleaseBankGuaranteeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ReleaseBankGuaranteeCommand, BankGuaranteeDto>
{
    public async Task<BankGuaranteeDto> HandleAsync(ReleaseBankGuaranteeCommand request, CancellationToken cancellationToken)
    {
        var guarantee = await obligations.GetBankGuaranteeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        guarantee.ReleaseBankGuarantee(request.ReleasedOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return guarantee.ToBankGuaranteeDto();
    }
}