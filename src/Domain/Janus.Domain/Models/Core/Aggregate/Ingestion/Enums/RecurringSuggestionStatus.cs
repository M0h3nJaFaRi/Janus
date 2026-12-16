using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Lifecycle of a detected recurring pattern suggestion (never auto-applies).</summary>
public enum RecurringSuggestionStatus : byte
{
    [Description("در انتظار")]
    Pending = 0,

    [Description("رد شده")]
    Dismissed = 1,
}