using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.LedgerTransactions;

public sealed class SimpleLedgerPostingTests
{
  private static readonly DateTimeOffset FixedInstant = new(1404, 9, 12, 8, 0, 0, TimeSpan.FromHours(3.5));

  [Fact]
  public void PostIncome_creates_balanced_posted_entry()
  {
    var ledgerId = Guid.NewGuid();
    var liquid = Account.Create(ledgerId, "Bank", AccountType.Asset, "IRR", liquidKind: LiquidAccountKind.Bank);
    var income = Account.Create(ledgerId, "Salary", AccountType.Income, "IRR");

    var result = SimpleLedgerPosting.PostIncome(
      Guid.NewGuid(),
      ledgerId,
      liquid,
      income,
      5_000_000m,
      "IRR",
      new DateOnly(2025, 12, 3),
      memo: "آذر",
      actor: 1,
      atUtc: FixedInstant);

    Assert.Equal(LedgerTransactionKind.Income, result.Kind);
    Assert.Equal(2, result.Entry.Lines.Count);
    Assert.Equal(0m, result.Entry.Lines.Sum(l => l.SignedAmount));
  }

  [Fact]
  public void PostTransfer_cross_currency_uses_functional_balance()
  {
    var ledgerId = Guid.NewGuid();
    var usd = Account.Create(ledgerId, "USD", AccountType.Asset, "USD", liquidKind: LiquidAccountKind.ForeignCurrency);
    var irr = Account.Create(ledgerId, "IRR cash", AccountType.Asset, "IRR", liquidKind: LiquidAccountKind.Cash);

    const decimal rate = 42_000m;
    var result = SimpleLedgerPosting.PostTransfer(
      Guid.NewGuid(),
      ledgerId,
      "IRR",
      usd,
      irr,
      100m,
      "USD",
      rate,
      new DateOnly(2025, 12, 3),
      memo: null,
      actor: 1,
      atUtc: FixedInstant);

    Assert.Equal(LedgerTransactionKind.Transfer, result.Kind);
    Assert.Equal(0m, result.Entry.Lines.Sum(l => l.FunctionalAmount!.Value));
  }
}