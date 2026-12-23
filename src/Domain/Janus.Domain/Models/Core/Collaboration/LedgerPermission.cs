using System.ComponentModel;

namespace Janus.Domain.Models.Core.Collaboration;

/// <summary>
/// Ledger-scoped capability checked against <see cref="LedgerMemberRole"/> (CPT-03).
/// </summary>
public enum LedgerPermission : byte
{
    /// <summary>Read ledger metadata and all read-only ledger data endpoints.</summary>
    [Description("مشاهدهٔ داده‌های دفتر")]
    ReadLedgerData = 0,

    /// <summary>Create, update, or delete ledger transactions and master data.</summary>
    [Description("ویرایش داده‌های دفتر")]
    WriteLedgerData = 1,

    /// <summary>Change ledger name, locale, and shell settings.</summary>
    [Description("تنظیمات دفتر")]
    ManageLedgerSettings = 2,

    /// <summary>Invite, change roles, or remove members.</summary>
    [Description("مدیریت اعضا")]
    ManageMembers = 3,

    /// <summary>Create, update, or delete webhook subscriptions.</summary>
    [Description("مدیریت وب‌هوک")]
    ManageWebhookSubscriptions = 4,

    /// <summary>View webhook outbox and delivery diagnostics.</summary>
    [Description("مشاهدهٔ وب‌هوک")]
    ViewWebhookDiagnostics = 5,

    /// <summary>Push offline sync mutations to the server.</summary>
    [Description("همگام‌سازی آفلاین")]
    PushSyncChanges = 6,

    /// <summary>View counterparties and loan balances (CPT-01).</summary>
    [Description("مشاهدهٔ طرف‌حساب")]
    ViewCounterparties = 7,

    /// <summary>Create or change counterparties and loan entries (CPT-01).</summary>
    [Description("مدیریت طرف‌حساب")]
    ManageCounterparties = 8,

    /// <summary>View shared expense splits (CPT-04).</summary>
    [Description("مشاهدهٔ تسهیم")]
    ViewExpenseShares = 9,

    /// <summary>Create or settle expense shares (CPT-04).</summary>
    [Description("مدیریت تسهیم")]
    ManageExpenseShares = 10,

    /// <summary>View projects and rollups (PRJ-01).</summary>
    [Description("مشاهدهٔ پروژه")]
    ViewProjects = 11,

    /// <summary>Create or change projects (PRJ-01).</summary>
    [Description("مدیریت پروژه")]
    ManageProjects = 12,

    /// <summary>Run read-only planning queries (PLN-01..06).</summary>
    [Description("ابزار برنامه‌ریزی")]
    ExecutePlanningReadModels = 13,

    /// <summary>View health score and scheduled summaries (RPT-10, RPT-11).</summary>
    [Description("گزارش و امتیاز سلامت")]
    ViewHealthScoreAndSummaries = 14,
}