using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.RecordExpense;
using Janus.Application.Contracts.LedgerTransactions.RecordIncome;
using Janus.Application.Contracts.LedgerTransactions.RecordTransfer;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerTransactions.Commands;

internal sealed class RecordIncomeAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<RecordIncomeTransactionCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(RecordIncomeTransactionCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordIncomeTransactionCommandHandler(
  MonthLockPostingGuard monthLock,
  ILedgerRepository ledgers,
  IAccountRepository accounts,
  IJournalEntryRepository journalEntries,
  ILedgerTransactionRepository transactions,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordIncomeTransactionCommand, LedgerTransactionDto>
{
  public async Task<LedgerTransactionDto> HandleAsync(RecordIncomeTransactionCommand request, CancellationToken cancellationToken)
  {
    await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

    var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Ledger", request.LedgerId);

    var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.LiquidAccountId);
    var income = await accounts.GetByIdAsync(request.LedgerId, request.IncomeAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.IncomeAccountId);

    var journalId = Guid.CreateVersion7();
    var txnId = Guid.CreateVersion7();
    var at = DateTimeOffset.UtcNow;

    var posting = SimpleLedgerPosting.PostIncome(
      journalId,
      request.LedgerId,
      liquid,
      income,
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

    _ = ledger;
    return facade.ToDto();
  }
}

internal sealed class RecordExpenseAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<RecordExpenseTransactionCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(RecordExpenseTransactionCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordExpenseTransactionCommandHandler(
  MonthLockPostingGuard monthLock,
  ILedgerRepository ledgers,
  IAccountRepository accounts,
  IJournalEntryRepository journalEntries,
  ILedgerTransactionRepository transactions,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordExpenseTransactionCommand, LedgerTransactionDto>
{
  public async Task<LedgerTransactionDto> HandleAsync(RecordExpenseTransactionCommand request, CancellationToken cancellationToken)
  {
    await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

    _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Ledger", request.LedgerId);

    var liquid = await accounts.GetByIdAsync(request.LedgerId, request.LiquidAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.LiquidAccountId);
    var expense = await accounts.GetByIdAsync(request.LedgerId, request.ExpenseAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.ExpenseAccountId);

    var journalId = Guid.CreateVersion7();
    var txnId = Guid.CreateVersion7();
    var at = DateTimeOffset.UtcNow;

    var posting = SimpleLedgerPosting.PostExpense(
      journalId,
      request.LedgerId,
      liquid,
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
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return facade.ToDto();
  }
}

internal sealed class RecordTransferAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<RecordTransferTransactionCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(RecordTransferTransactionCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordTransferTransactionCommandHandler(
  MonthLockPostingGuard monthLock,
  ILedgerRepository ledgers,
  IAccountRepository accounts,
  IJournalEntryRepository journalEntries,
  ILedgerTransactionRepository transactions,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordTransferTransactionCommand, LedgerTransactionDto>
{
  public async Task<LedgerTransactionDto> HandleAsync(RecordTransferTransactionCommand request, CancellationToken cancellationToken)
  {
    await monthLock.EnsureAllowsPostingAsync(request.LedgerId, request.OccurredOn, cancellationToken).ConfigureAwait(false);

    var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Ledger", request.LedgerId);

    var from = await accounts.GetByIdAsync(request.LedgerId, request.FromAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.FromAccountId);
    var to = await accounts.GetByIdAsync(request.LedgerId, request.ToAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.ToAccountId);

    var journalId = Guid.CreateVersion7();
    var txnId = Guid.CreateVersion7();
    var at = DateTimeOffset.UtcNow;

    var posting = SimpleLedgerPosting.PostTransfer(
      journalId,
      request.LedgerId,
      ledger.BaseCurrencyCode,
      from,
      to,
      request.Amount,
      request.CurrencyCode,
      request.ExchangeRate,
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