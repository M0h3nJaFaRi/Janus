using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.UnitTests.ValueObjects;

public sealed class MoneyTests
{
    [Fact]
    public void Add_requires_same_currency()
    {
        var a = Money.Create(10m, "IRR");
        var b = Money.Create(5m, "USD");
        Assert.Throws<ArgumentException>(() => Money.Add(a, b));
    }

    [Fact]
    public void Negate_inverts_amount()
    {
        var money = Money.Create(42.5m, "IRR");
        Assert.Equal(-42.5m, money.Negate().Amount);
    }
}