using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateReceivedCheque;
using Janus.Application.Contracts.Obligations.ReceivedCheques;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal sealed class CreateReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<CreateReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateReceivedChequeCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateReceivedChequeCommand, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(CreateReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Receivable, request.CurrencyCode);

        var cheque = Obligation.CreateReceivedCheque(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.DueOn,
            request.Amount,
            request.SayadId,
            request.BankName,
            request.ChequeNumber,
            request.Memo);

        await obligations.AddAsync(cheque, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class ListReceivedChequesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListReceivedChequesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListReceivedChequesQuery request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.ViewerAsync<ListReceivedChequesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListReceivedChequesQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListReceivedChequesQuery, IReadOnlyList<ReceivedChequeDto>>
{
    public async Task<IReadOnlyList<ReceivedChequeDto>> HandleAsync(ListReceivedChequesQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListReceivedChequesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToReceivedChequeDto()).ToArray();
    }
}

internal sealed class GetReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetReceivedChequeQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetReceivedChequeQuery request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.ViewerAsync<GetReceivedChequeQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetReceivedChequeQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetReceivedChequeQuery, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(GetReceivedChequeQuery request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetReceivedChequeByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class DepositReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DepositReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DepositReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<DepositReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class DepositReceivedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DepositReceivedChequeCommand, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(DepositReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetReceivedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.DepositReceivedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class EndorseReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<EndorseReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(EndorseReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<EndorseReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class EndorseReceivedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<EndorseReceivedChequeCommand, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(EndorseReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetReceivedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.EndorseReceivedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class ReturnReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ReturnReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ReturnReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<ReturnReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ReturnReceivedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ReturnReceivedChequeCommand, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(ReturnReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetReceivedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.ReturnReceivedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class BounceReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<BounceReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(BounceReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<BounceReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class BounceReceivedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<BounceReceivedChequeCommand, ReceivedChequeDto>
{
    public async Task<ReceivedChequeDto> HandleAsync(BounceReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetReceivedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.BounceReceivedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToReceivedChequeDto();
    }
}

internal sealed class ClearReceivedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ClearReceivedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ClearReceivedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<ClearReceivedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ClearReceivedChequeCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ClearReceivedChequeCommand, ClearChequeResultDto>
{
    public async Task<ClearChequeResultDto> HandleAsync(ClearReceivedChequeCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.ClearedOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetReceivedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        var details = obligation.Cheque ?? throw new InvalidOperationException("Missing cheque details.");

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, obligation.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", obligation.ObligationAccountId);
        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = InstallmentLedgerPosting.PostInstallmentSettlement(
            obligation.Direction,
            journalId,
            request.LedgerId,
            obligationAccount,
            liquid,
            details.Amount,
            obligation.CurrencyCode,
            request.ClearedOn,
            request.Memo,
            actor: null,
            atUtc: at);

        obligation.ClearReceivedCheque(request.ClearedOn, journalId, txnId, at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.ClearedOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var status = obligation.Cheque!.ReceivedStatus!.Value;
        return new ClearChequeResultDto(
            obligation.Id,
            facade.Id,
            journalId,
            (byte)status,
            details.Amount,
            obligation.CurrencyCode);
    }
}