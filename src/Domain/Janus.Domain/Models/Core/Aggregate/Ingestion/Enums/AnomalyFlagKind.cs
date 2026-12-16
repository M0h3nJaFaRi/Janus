using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

public enum AnomalyFlagKind : byte
{
    [Description("مبلغ غیرعادی")]
    CategoryAmount = 0,

    [Description("تکراری احتمالی")]
    DuplicateTransaction = 1,
}