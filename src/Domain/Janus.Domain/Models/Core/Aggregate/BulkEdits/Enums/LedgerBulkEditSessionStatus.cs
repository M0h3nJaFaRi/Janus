namespace Janus.Domain.Models.Core.Aggregate.BulkEdits.Enums;

public enum LedgerBulkEditSessionStatus : byte
{
    Applied = 0,
    Undone = 1,
}