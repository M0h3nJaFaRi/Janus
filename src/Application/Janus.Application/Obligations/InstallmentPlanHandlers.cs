using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateInstallmentPlan;
using Janus.Application.Contracts.Obligations.GetInstallmentPlan;
using Janus.Application.Contracts.Obligations.ListInstallmentPlans;
using Janus.Application.Contracts.Obligations.MarkInstallmentDue;
using Janus.Application.Contracts.Obligations.MarkInstallmentOverdue;
using Janus.Application.Contracts.Obligations.PayInstallment;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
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

internal sealed class CreateInstallmentPlanAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateInstallmentPlanCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateInstallmentPlanCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateInstallmentPlanCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateInstallmentPlanCommand, InstallmentPlanDto>
{
    public async Task<InstallmentPlanDto> HandleAsync(CreateInstallmentPlanCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var direction = (ObligationDirection)request.Direction;
        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, request.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.ObligationAccountId);

        ValidateObligationAccount(obligationAccount, direction, request.CurrencyCode);

        var schedule = request.Schedule.Select(s => (s.DueOn, s.Amount)).ToArray();
        var plan = Obligation.CreateInstallmentPlan(
            Guid.CreateVersion7(),
            request.LedgerId,
            direction,
            request.Title,
            request.ObligationAccountId,
            request.CurrencyCode,
            schedule,
            request.Memo);

        await obligations.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return plan.ToInstallmentPlanDto();
    }

    private static void ValidateObligationAccount(
        Domain.Models.Core.Aggregate.Accounts.Account account,
        ObligationDirection direction,
        string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(account.CurrencyCode, code, StringComparison.Ordinal))
            throw new InvalidOperationException("Obligation currency must match the obligation account currency.");

        if (direction == ObligationDirection.Payable)
        {
            if (account.Type != AccountType.Liability)
                throw new InvalidOperationException("Payable plans require a liability obligation account.");
        }
        else if (account.Type != AccountType.Asset)
        {
            throw new InvalidOperationException("Receivable plans require an asset obligation account.");
        }
    }
}

internal sealed class ListInstallmentPlansAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListInstallmentPlansQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListInstallmentPlansQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListInstallmentPlansQueryHandler(IObligationRepository obligations)
    : IQueryHandler<ListInstallmentPlansQuery, IReadOnlyList<InstallmentPlanDto>>
{
    public async Task<IReadOnlyList<InstallmentPlanDto>> HandleAsync(
        ListInstallmentPlansQuery request,
        CancellationToken cancellationToken)
    {
        var list = await obligations.ListInstallmentPlansAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(o => o.ToInstallmentPlanDto()).ToArray();
    }
}

internal sealed class GetInstallmentPlanAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetInstallmentPlanQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetInstallmentPlanQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetInstallmentPlanQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetInstallmentPlanQuery, InstallmentPlanDto>
{
    public async Task<InstallmentPlanDto> HandleAsync(GetInstallmentPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await obligations.GetInstallmentPlanByIdAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);
        return plan.ToInstallmentPlanDto();
    }
}

internal sealed class MarkInstallmentDueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkInstallmentDueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkInstallmentDueCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class MarkInstallmentDueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkInstallmentDueCommand, InstallmentPlanDto>
{
    public async Task<InstallmentPlanDto> HandleAsync(MarkInstallmentDueCommand request, CancellationToken cancellationToken)
    {
        var plan = await obligations.GetInstallmentPlanByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        plan.MarkInstallmentDue(request.InstallmentId);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return plan.ToInstallmentPlanDto();
    }
}

internal sealed class MarkInstallmentOverdueAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkInstallmentOverdueCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkInstallmentOverdueCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class MarkInstallmentOverdueCommandHandler(
    IObligationRepository obligations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkInstallmentOverdueCommand, InstallmentPlanDto>
{
    public async Task<InstallmentPlanDto> HandleAsync(MarkInstallmentOverdueCommand request, CancellationToken cancellationToken)
    {
        var plan = await obligations.GetInstallmentPlanByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        plan.MarkInstallmentOverdue(request.InstallmentId);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return plan.ToInstallmentPlanDto();
    }
}

internal sealed class PayInstallmentAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PayInstallmentCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PayInstallmentCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class PayInstallmentCommandHandler(
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IObligationRepository obligations,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<PayInstallmentCommand, PayInstallmentResultDto>
{
    public async Task<PayInstallmentResultDto> HandleAsync(PayInstallmentCommand request, CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.PaidOn, cancellationToken).ConfigureAwait(false);

        var plan = await obligations.GetInstallmentPlanByIdForUpdateAsync(request.LedgerId, request.ObligationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Obligation", request.ObligationId);

        var installment = plan.Installments.FirstOrDefault(i => i.Id == request.InstallmentId)
            ?? throw new NotFoundException("ObligationInstallment", request.InstallmentId);

        var obligationAccount = await accounts.GetByIdAsync(request.LedgerId, plan.ObligationAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", plan.ObligationAccountId);
        var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.LiquidAccountId);

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = InstallmentLedgerPosting.PostInstallmentSettlement(
            plan.Direction,
            journalId,
            request.LedgerId,
            obligationAccount,
            liquid,
            installment.Amount,
            plan.CurrencyCode,
            request.PaidOn,
            request.Memo,
            actor: null,
            atUtc: at);

        plan.PayInstallment(request.InstallmentId, request.PaidOn, journalId, txnId, at);

        var facade = LedgerTransaction.Create(
            txnId,
            request.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            request.PaidOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            request.Memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var updated = plan.Installments.First(i => i.Id == request.InstallmentId);
        return new PayInstallmentResultDto(
            plan.Id,
            updated.Id,
            facade.Id,
            journalId,
            (byte)updated.Status,
            installment.Amount,
            plan.CurrencyCode);
    }
}