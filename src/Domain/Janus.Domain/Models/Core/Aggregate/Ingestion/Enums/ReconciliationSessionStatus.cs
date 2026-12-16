using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

public enum ReconciliationSessionStatus : byte
{
    [Description("باز")]
    Open = 0,

    [Description("بسته")]
    Closed = 1,
}