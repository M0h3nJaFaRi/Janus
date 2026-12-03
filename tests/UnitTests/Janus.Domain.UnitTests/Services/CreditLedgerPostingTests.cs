using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class CreditLedgerPostingTests
{
  [Fact]
  public void PostCreditPurchase_balances_expense_and_liability()
  {
    var ledgerId = Guid.CreateVersion7();
    var liability = Account.Create(ledgerId, "Card", AccountType.Liability, "IRR", liabilityKind: LiabilityAccountKind.CreditCard);
    var expense = Account.Create(ledgerId, "Groceries", AccountType.Expense, "IRR");
    var at = DateTimeOffset.UtcNow;

    var result = CreditLedgerPosting.PostCreditPurchase(
      Guid.CreateVersion7(),
      ledgerId,
      liability,
      expense,
      120_000m,
      "IRR",
      new DateOnly(2025, 3, 21),
      memo: null,
      actor: null,
      atUtc: at);

    Assert.Equal(2, result.Entry.Lines.Count);
    Assert.True(JournalEntryBalance.Evaluate(result.Entry.Lines).IsBalanced);
  }
}