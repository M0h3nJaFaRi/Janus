using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateIssuedCheque;
using Janus.Application.Contracts.Obligations.IssuedCheques;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal static class IssuedChequeAuthorization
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

internal sealed class CreateIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<CreateIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateIssuedChequeCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IChequeBookRepository chequeBooks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateIssuedChequeCommand, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(CreateIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        var obligationId = Guid.CreateVersion7();
        var chequeNumber = request.ChequeNumber;
        var bankName = request.BankName;
        Guid? chequeBookId = request.ChequeBookId;
        Guid? chequeLeafId = request.ChequeLeafId;

        if (request.ChequeBookId.HasValue)
        {
            var book = await chequeBooks.GetByIdForUpdateAsync(request.LedgerId, request.ChequeBookId.Value, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("ChequeBook", request.ChequeBookId.Value);

            var leaf = book.ReserveLeafForIssuance(request.ChequeLeafId);
            chequeLeafId = leaf.Id;
            chequeBookId = book.Id;
            chequeNumber = string.IsNullOrWhiteSpace(chequeNumber) ? leaf.SerialNumber : chequeNumber.Trim();
            bankName ??= book.BankName;
            book.LinkLeafToIssuedCheque(leaf.Id, obligationId);
        }

        var cheque = Obligation.CreateIssuedCheque(
            obligationId,
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.DueOn,
            request.Amount,
            request.SayadId,
            bankName,
            chequeNumber,
            chequeBookId,
            chequeLeafId,
            request.Memo);

        await obligations.AddAsync(cheque, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class ListIssuedChequesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListIssuedChequesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListIssuedChequesQuery request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.ViewerAsync<ListIssuedChequesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListIssuedChequesQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListIssuedChequesQuery, IReadOnlyList<IssuedChequeDto>>
{
    public async Task<IReadOnlyList<IssuedChequeDto>> HandleAsync(ListIssuedChequesQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListIssuedChequesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToIssuedChequeDto()).ToArray();
    }
}

internal sealed class GetIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetIssuedChequeQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetIssuedChequeQuery request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.ViewerAsync<GetIssuedChequeQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetIssuedChequeQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetIssuedChequeQuery, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(GetIssuedChequeQuery request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetIssuedChequeByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class IssueIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<IssueIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(IssueIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<IssueIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class IssueIssuedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<IssueIssuedChequeCommand, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(IssueIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetIssuedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.IssueCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class PresentIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PresentIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PresentIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<PresentIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class PresentIssuedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PresentIssuedChequeCommand, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(PresentIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetIssuedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.PresentIssuedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class BounceIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<BounceIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(BounceIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<BounceIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class BounceIssuedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<BounceIssuedChequeCommand, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(BounceIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetIssuedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.BounceIssuedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class CancelIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CancelIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CancelIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<CancelIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CancelIssuedChequeCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CancelIssuedChequeCommand, IssuedChequeDto>
{
    public async Task<IssuedChequeDto> HandleAsync(CancelIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        var cheque = await obligations.GetIssuedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        cheque.CancelIssuedCheque();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cheque.ToIssuedChequeDto();
    }
}

internal sealed class ClearIssuedChequeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ClearIssuedChequeCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ClearIssuedChequeCommand request, CancellationToken cancellationToken) =>
        IssuedChequeAuthorization.EditorAsync<ClearIssuedChequeCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ClearIssuedChequeCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ClearIssuedChequeCommand, ClearChequeResultDto>
{
    public async Task<ClearChequeResultDto> HandleAsync(ClearIssuedChequeCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.ClearedOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetIssuedChequeByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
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

        obligation.ClearIssuedCheque(request.ClearedOn, journalId, txnId, at);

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

        var status = obligation.Cheque!.IssuedStatus!.Value;
        return new ClearChequeResultDto(
            obligation.Id,
            facade.Id,
            journalId,
            (byte)status,
            details.Amount,
            obligation.CurrencyCode);
    }
}