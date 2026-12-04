using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateUtilityBill;
using Janus.Application.Contracts.Obligations.UtilityBills;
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

internal static class UtilityBillAuthorization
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

internal sealed class CreateUtilityBillAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateUtilityBillCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateUtilityBillCommand request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.EditorAsync<CreateUtilityBillCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CreateUtilityBillCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateUtilityBillCommand, UtilityBillDto>
{
    public async Task<UtilityBillDto> HandleAsync(CreateUtilityBillCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);
        ChequeObligationHelpers.ValidateObligationAccount(obligationAccount, ObligationDirection.Payable, request.CurrencyCode);

        var bill = Obligation.CreateUtilityBill(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            request.ProviderName,
            request.BillId,
            request.PaymentId,
            request.DueOn,
            request.Amount,
            request.Memo);

        await obligations.AddAsync(bill, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToUtilityBillDto();
    }
}

internal sealed class ListUtilityBillsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListUtilityBillsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListUtilityBillsQuery request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.ViewerAsync<ListUtilityBillsQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListUtilityBillsQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListUtilityBillsQuery, IReadOnlyList<UtilityBillDto>>
{
    public async Task<IReadOnlyList<UtilityBillDto>> HandleAsync(ListUtilityBillsQuery request, CancellationToken cancellationToken)
    {
        var list = await obligations.ListUtilityBillsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToUtilityBillDto()).ToArray();
    }
}

internal sealed class GetUtilityBillAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetUtilityBillQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetUtilityBillQuery request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.ViewerAsync<GetUtilityBillQuery>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetUtilityBillQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetUtilityBillQuery, UtilityBillDto>
{
    public async Task<UtilityBillDto> HandleAsync(GetUtilityBillQuery request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetUtilityBillByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return bill.ToUtilityBillDto();
    }
}

internal sealed class MarkUtilityBillDueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkUtilityBillDueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkUtilityBillDueCommand request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.EditorAsync<MarkUtilityBillDueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkUtilityBillDueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkUtilityBillDueCommand, UtilityBillDto>
{
    public async Task<UtilityBillDto> HandleAsync(MarkUtilityBillDueCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetUtilityBillByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.MarkUtilityBillDue();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToUtilityBillDto();
    }
}

internal sealed class MarkUtilityBillOverdueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkUtilityBillOverdueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkUtilityBillOverdueCommand request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.EditorAsync<MarkUtilityBillOverdueCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class MarkUtilityBillOverdueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkUtilityBillOverdueCommand, UtilityBillDto>
{
    public async Task<UtilityBillDto> HandleAsync(MarkUtilityBillOverdueCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetUtilityBillByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.MarkUtilityBillOverdue();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToUtilityBillDto();
    }
}

internal sealed class CancelUtilityBillAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CancelUtilityBillCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CancelUtilityBillCommand request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.EditorAsync<CancelUtilityBillCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class CancelUtilityBillCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CancelUtilityBillCommand, UtilityBillDto>
{
    public async Task<UtilityBillDto> HandleAsync(CancelUtilityBillCommand request, CancellationToken cancellationToken)
    {
        var bill = await obligations.GetUtilityBillByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        bill.CancelUtilityBill();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return bill.ToUtilityBillDto();
    }
}

internal sealed class PayUtilityBillAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PayUtilityBillCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PayUtilityBillCommand request, CancellationToken cancellationToken) =>
        UtilityBillAuthorization.EditorAsync<PayUtilityBillCommand>(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class PayUtilityBillCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PayUtilityBillCommand, PayObligationResultDto>
{
    public async Task<PayObligationResultDto> HandleAsync(PayUtilityBillCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.PaidOn, cancellationToken).ConfigureAwait(false);

        var obligation = await obligations.GetUtilityBillByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        var details = obligation.UtilityBill ?? throw new InvalidOperationException("Missing utility-bill details.");

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, obligation.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", obligation.ObligationAccountId);
        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);

        var bundle = PayableObligationSettlement.Build(
            request.LedgerId, obligationAccount, liquid, details.Amount, obligation.CurrencyCode, request.PaidOn, request.Memo);

        obligation.PayUtilityBill(request.PaidOn, bundle.Entry.Id, bundle.Facade.Id);

        await journalEntries.AddAsync(bundle.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(bundle.Facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PayObligationResultDto(
            obligation.Id,
            bundle.Facade.Id,
            bundle.Entry.Id,
            (byte)obligation.UtilityBill!.Status,
            details.Amount,
            obligation.CurrencyCode);
    }
}