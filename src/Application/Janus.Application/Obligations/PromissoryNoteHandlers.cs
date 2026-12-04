using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreatePromissoryNote;
using Janus.Application.Contracts.Obligations.PromissoryNotes;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal static class PromissoryNoteAuthorization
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

internal sealed class CreatePromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreatePromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreatePromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<CreatePromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreatePromissoryNoteCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreatePromissoryNoteCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(CreatePromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var direction = (ObligationDirection)request.Direction;
        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, direction, request.CurrencyCode);

        var id = Guid.CreateVersion7();
        var note = direction == ObligationDirection.Payable
            ? Obligation.CreatePayablePromissoryNote(
                id, request.LedgerId, request.Title, request.ObligationAccountId, request.CurrencyCode,
                request.DueOn, request.Amount, request.CounterpartyName, request.SerialNumber, request.Memo)
            : Obligation.CreateReceivablePromissoryNote(
                id, request.LedgerId, request.Title, request.ObligationAccountId, request.CurrencyCode,
                request.DueOn, request.Amount, request.CounterpartyName, request.SerialNumber, request.Memo);

        await obligations.AddAsync(note, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class ListPromissoryNotesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListPromissoryNotesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListPromissoryNotesQuery request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.ViewerAsync<ListPromissoryNotesQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListPromissoryNotesQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListPromissoryNotesQuery, IReadOnlyList<PromissoryNoteDto>>
{
    public async Task<IReadOnlyList<PromissoryNoteDto>> HandleAsync(ListPromissoryNotesQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListPromissoryNotesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToPromissoryNoteDto()).ToArray();
    }
}

internal sealed class GetPromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetPromissoryNoteQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetPromissoryNoteQuery request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.ViewerAsync<GetPromissoryNoteQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetPromissoryNoteQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetPromissoryNoteQuery, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(GetPromissoryNoteQuery request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class IssuePayablePromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<IssuePayablePromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(IssuePayablePromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<IssuePayablePromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class IssuePayablePromissoryNoteCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<IssuePayablePromissoryNoteCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(IssuePayablePromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        note.IssuePayablePromissoryNote();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class MarkPromissoryNoteDueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkPromissoryNoteDueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkPromissoryNoteDueCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<MarkPromissoryNoteDueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkPromissoryNoteDueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkPromissoryNoteDueCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(MarkPromissoryNoteDueCommand request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        if (note.Direction == ObligationDirection.Payable)
            note.MarkPayablePromissoryNoteDue();
        else
            note.MarkReceivablePromissoryNoteDue();

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class CancelPayablePromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CancelPayablePromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CancelPayablePromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<CancelPayablePromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CancelPayablePromissoryNoteCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CancelPayablePromissoryNoteCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(CancelPayablePromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        note.CancelPayablePromissoryNote();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class ReturnReceivablePromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ReturnReceivablePromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ReturnReceivablePromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<ReturnReceivablePromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ReturnReceivablePromissoryNoteCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ReturnReceivablePromissoryNoteCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(ReturnReceivablePromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        note.ReturnReceivablePromissoryNote();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class DefaultPromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DefaultPromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DefaultPromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<DefaultPromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class DefaultPromissoryNoteCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DefaultPromissoryNoteCommand, PromissoryNoteDto>
{
    public async Task<PromissoryNoteDto> HandleAsync(DefaultPromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        if (note.Direction == ObligationDirection.Payable)
            note.DefaultPayablePromissoryNote();
        else
            note.DefaultReceivablePromissoryNote();

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note.ToPromissoryNoteDto();
    }
}

internal sealed class SettlePromissoryNoteAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SettlePromissoryNoteCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(SettlePromissoryNoteCommand request, CancellationToken cancellationToken) =>
        PromissoryNoteAuthorization.EditorAsync<SettlePromissoryNoteCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class SettlePromissoryNoteCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<SettlePromissoryNoteCommand, SettlePromissoryNoteResultDto>
{
    public async Task<SettlePromissoryNoteResultDto> HandleAsync(SettlePromissoryNoteCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.SettledOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetPromissoryNoteByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        var details = obligation.PromissoryNote ?? throw new InvalidOperationException("Missing promissory-note details.");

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
            request.SettledOn,
            request.Memo,
            actor: null,
            atUtc: at);

        if (obligation.Direction == ObligationDirection.Payable)
            obligation.SettlePayablePromissoryNote(request.SettledOn, journalId, txnId, at);
        else
            obligation.CollectReceivablePromissoryNote(request.SettledOn, journalId, txnId, at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.SettledOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var statusByte = obligation.Direction == ObligationDirection.Payable
            ? (byte)obligation.PromissoryNote!.PayableStatus!.Value
            : (byte)obligation.PromissoryNote!.ReceivableStatus!.Value;

        return new SettlePromissoryNoteResultDto(
            obligation.Id,
            facade.Id,
            journalId,
            statusByte,
            details.Amount,
            obligation.CurrencyCode);
    }
}