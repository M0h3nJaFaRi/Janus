using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class LedgerExpenseShareTests
{
    [Fact]
    public void Create_requires_payer_among_participants()
    {
        var shareId = Guid.CreateVersion7();
        var payer = Guid.CreateVersion7();
        var other = Guid.CreateVersion7();
        var total = Money.Create(100m, "IRR");

        var participants = new[]
        {
            ExpenseShareParticipant.Create(Guid.CreateVersion7(), shareId, other, 1, 1, total),
        };

        Assert.Throws<InvalidOperationException>(() =>
            LedgerExpenseShare.Create(shareId, Guid.CreateVersion7(), "Dinner", total, payer, DateOnly.FromDateTime(DateTime.UtcNow), participants));
    }
}