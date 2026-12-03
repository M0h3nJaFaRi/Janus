using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ingestion;
using Janus.Application.Contracts.Ingestion.CommitImport;
using Janus.Application.Contracts.Ingestion.PreviewImport;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion.Commands;

internal sealed class PreviewImportAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<PreviewLedgerImportCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(PreviewLedgerImportCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class PreviewLedgerImportCommandHandler(
  LedgerImportRowParser parser,
  IImportRowFingerprintRepository fingerprints) : ICommandHandler<PreviewLedgerImportCommand, ImportPreviewResultDto>
{
  public async Task<ImportPreviewResultDto> HandleAsync(PreviewLedgerImportCommand request, CancellationToken cancellationToken)
  {
    var rows = parser.Parse(
      request.LedgerId,
      request.Format,
      request.Mapping,
      request.FileContent,
      request.DefaultCurrencyCode,
      request.AmountIsToman);

    var output = new List<ImportRowPreviewDto>(rows.Count);
    foreach (var row in rows)
    {
      var duplicate = await fingerprints.GetByHashAsync(request.LedgerId, row.ContentHash, cancellationToken).ConfigureAwait(false);
      output.Add(row with { WillSkipAsDuplicate = duplicate is not null });
    }

    var valid = output.Count(r => r.Errors.Count == 0);
    var errors = output.Count(r => r.Errors.Count > 0);
    var dups = output.Count(r => r.WillSkipAsDuplicate);

    return new ImportPreviewResultDto(output.Count, valid, errors, dups, output);
  }
}

internal sealed class CommitImportAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<CommitLedgerImportCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(CommitLedgerImportCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CommitLedgerImportCommandHandler(
  LedgerImportRowParser parser,
  MonthLockPostingGuard monthLock,
  ILedgerRepository ledgers,
  IAccountRepository accounts,
  IJournalEntryRepository journalEntries,
  ILedgerTransactionRepository transactions,
  IImportRowFingerprintRepository fingerprints,
  ITransactionCategoryRepository categories,
  ILedgerTransactionClassificationRepository classification,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<CommitLedgerImportCommand, ImportCommitResultDto>
{
  public async Task<ImportCommitResultDto> HandleAsync(CommitLedgerImportCommand request, CancellationToken cancellationToken)
  {
    _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Ledger", request.LedgerId);

    var liquidDefault = await accounts.GetByIdAsync(request.LedgerId, request.DefaultLiquidAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.DefaultLiquidAccountId);
    var incomeDefault = await accounts.GetByIdAsync(request.LedgerId, request.DefaultIncomeAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.DefaultIncomeAccountId);
    var expenseDefault = await accounts.GetByIdAsync(request.LedgerId, request.DefaultExpenseAccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.DefaultExpenseAccountId);

    var rows = parser.Parse(
      request.LedgerId,
      request.Format,
      request.Mapping,
      request.FileContent,
      request.DefaultCurrencyCode,
      request.AmountIsToman);

    var created = new List<Guid>();
    var skipped = 0;
    var errors = 0;
    var at = DateTimeOffset.UtcNow;

    foreach (var row in rows)
    {
      if (row.Errors.Count > 0) { errors++; continue; }

      if (await fingerprints.GetByHashAsync(request.LedgerId, row.ContentHash, cancellationToken).ConfigureAwait(false) is not null)
      {
        skipped++;
        continue;
      }

      var liquid = liquidDefault;
      if (!string.IsNullOrWhiteSpace(row.LiquidAccountCode))
      {
        liquid = await accounts.GetByCodeAsync(request.LedgerId, row.LiquidAccountCode!, cancellationToken).ConfigureAwait(false)
          ?? liquidDefault;
      }

      var kind = row.Kind ?? LedgerTransactionKindApi.Expense;
      var amount = row.Amount!.Value;
      var occurred = row.OccurredOn!.Value;
      var currency = row.CurrencyCode ?? request.DefaultCurrencyCode;

      await monthLock.EnsureAllowsPostingAsync(request.LedgerId, occurred, cancellationToken).ConfigureAwait(false);

      var journalId = Guid.CreateVersion7();
      var txnId = Guid.CreateVersion7();

      var posting = kind switch
      {
        LedgerTransactionKindApi.Income => SimpleLedgerPosting.PostIncome(
          journalId, request.LedgerId, liquid, incomeDefault, amount, currency, occurred, row.Memo, null, at),
        _ => SimpleLedgerPosting.PostExpense(
          journalId, request.LedgerId, liquid, expenseDefault, amount, currency, occurred, row.Memo, null, at),
      };

      var facade = LedgerTransaction.Create(
        txnId,
        request.LedgerId,
        posting.Kind,
        posting.Entry.Id,
        occurred,
        posting.Amount,
        posting.CurrencyCode,
        posting.PrimaryAccountId,
        posting.CounterAccountId,
        row.Memo);

      await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
      await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);

      if (!string.IsNullOrWhiteSpace(row.CategoryName))
      {
        var categoryList = await categories.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var match = categoryList.FirstOrDefault(c => string.Equals(c.Name, row.CategoryName, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
          var split = LedgerTransactionCategorySplit.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            txnId,
            match.Id,
            amount);
          await classification.ReplaceSplitsAsync(request.LedgerId, txnId, [split], cancellationToken).ConfigureAwait(false);
        }
      }

      var finger = ImportRowFingerprint.Create(
        Guid.CreateVersion7(),
        request.LedgerId,
        row.ContentHash,
        row.RowNumber,
        txnId);
      await fingerprints.AddAsync(finger, cancellationToken).ConfigureAwait(false);

      created.Add(txnId);
    }

    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return new ImportCommitResultDto(created.Count, skipped, errors, created);
  }
}