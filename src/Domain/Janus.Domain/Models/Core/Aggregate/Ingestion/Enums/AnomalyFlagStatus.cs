using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

public enum AnomalyFlagStatus : byte
{
    [Description("باز")]
    Open = 0,

    [Description("رد شده")]
    Dismissed = 1,
}