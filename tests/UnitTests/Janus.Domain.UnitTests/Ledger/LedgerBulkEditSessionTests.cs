using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Enums;
using Xunit;

namespace Janus.Domain.UnitTests.Ledger;

public sealed class LedgerBulkEditSessionTests
{
    [Fact]
    public void MarkUndone_transitions_applied_session()
    {
        var ledgerId = Guid.CreateVersion7();
        var sessionId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();

        var change = LedgerBulkEditChange.Create(
            Guid.CreateVersion7(),
            ledgerId,
            sessionId,
            txnId,
            """{"memo":"a","splits":[],"tagIds":[]}""");

        var session = LedgerBulkEditSession.CreateApplied(sessionId, ledgerId, "idem-1", [change]);

        Assert.Equal(LedgerBulkEditSessionStatus.Applied, session.Status);

        session.MarkUndone();
        Assert.Equal(LedgerBulkEditSessionStatus.Undone, session.Status);
    }
}