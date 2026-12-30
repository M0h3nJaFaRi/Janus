using System.Reflection;
using Common.Domain.Core;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Categories;
using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.Planning;
using Janus.Domain.Models.Core.Aggregate.Projects;
using Janus.Domain.Models.Core.Aggregate.Reporting;
using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;
using Janus.Domain.Models.Core.Aggregate.SavedSearches;
using Janus.Domain.Models.Core.Aggregate.Tags;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformSync;
using Janus.Domain.Models.Core.Aggregate.Users;
using Microsoft.EntityFrameworkCore;
using Common.Infrastructure.Persistence.EF.DbContexts;

namespace Janus.Infrastructure.Persistence.EF.DbContexts;

/// <summary>
/// Janus accounting service MySQL DbContext.
/// </summary>
public sealed class JanusDbContext : BaseDbContext
{
    private readonly ILedgerTenantContext _ledgerTenant;

    public JanusDbContext(DbContextOptions<JanusDbContext> options, ILedgerTenantContext ledgerTenant)
        : base(options)
    {
        _ledgerTenant = ledgerTenant ?? throw new ArgumentNullException(nameof(ledgerTenant));
    }

    /// <summary>
    /// Active ledger for global tenant filter (null = all visible).
    /// </summary>
    public Guid? CurrentLedgerId => _ledgerTenant.LedgerId;

    public DbSet<User> Users => Set<User>();

    public DbSet<Ledger> Ledgers => Set<Ledger>();

    public DbSet<LedgerMember> LedgerMembers => Set<LedgerMember>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<ChangeLog> ChangeLogs => Set<ChangeLog>();

    public DbSet<LedgerSyncCursor> LedgerSyncCursors => Set<LedgerSyncCursor>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    public DbSet<JournalLine> JournalLines => Set<JournalLine>();

    public DbSet<LedgerTransaction> LedgerTransactions => Set<LedgerTransaction>();

    public DbSet<TransactionCategory> TransactionCategories => Set<TransactionCategory>();

    public DbSet<TransactionTag> TransactionTags => Set<TransactionTag>();

    public DbSet<LedgerTransactionCategorySplit> LedgerTransactionCategorySplits => Set<LedgerTransactionCategorySplit>();

    public DbSet<LedgerTransactionTagLink> LedgerTransactionTagLinks => Set<LedgerTransactionTagLink>();

    public DbSet<ImportProfile> ImportProfiles => Set<ImportProfile>();

    public DbSet<ImportRowFingerprint> ImportRowFingerprints => Set<ImportRowFingerprint>();

    public DbSet<SmsTemplatePack> SmsTemplatePacks => Set<SmsTemplatePack>();

    public DbSet<IngestionRule> IngestionRules => Set<IngestionRule>();

    public DbSet<IngestionRuleExecution> IngestionRuleExecutions => Set<IngestionRuleExecution>();

    public DbSet<IngestionRecurringSuggestion> IngestionRecurringSuggestions => Set<IngestionRecurringSuggestion>();

    public DbSet<ReconciliationSession> ReconciliationSessions => Set<ReconciliationSession>();

    public DbSet<ReconciliationSessionLine> ReconciliationSessionLines => Set<ReconciliationSessionLine>();

    public DbSet<IngestionAnomalyFlag> IngestionAnomalyFlags => Set<IngestionAnomalyFlag>();

    public DbSet<BudgetLedgerSettings> BudgetLedgerSettings => Set<BudgetLedgerSettings>();

    public DbSet<BudgetPeriod> BudgetPeriods => Set<BudgetPeriod>();

    public DbSet<BudgetCategoryAllocation> BudgetCategoryAllocations => Set<BudgetCategoryAllocation>();

    public DbSet<BudgetEnvelope> BudgetEnvelopes => Set<BudgetEnvelope>();

    public DbSet<BudgetEnvelopeFunding> BudgetEnvelopeFundings => Set<BudgetEnvelopeFunding>();

    public DbSet<BudgetSavingsGoal> BudgetSavingsGoals => Set<BudgetSavingsGoal>();

    public DbSet<BudgetGoalTemplate> BudgetGoalTemplates => Set<BudgetGoalTemplate>();

    public DbSet<BudgetGoalPeriodContribution> BudgetGoalPeriodContributions => Set<BudgetGoalPeriodContribution>();

    public DbSet<BudgetRoundUpRule> BudgetRoundUpRules => Set<BudgetRoundUpRule>();

    public DbSet<LedgerRecurringRule> LedgerRecurringRules => Set<LedgerRecurringRule>();

    public DbSet<LedgerRecurringOccurrence> LedgerRecurringOccurrences => Set<LedgerRecurringOccurrence>();

    public DbSet<LedgerLiabilityProfile> LedgerLiabilityProfiles => Set<LedgerLiabilityProfile>();

    public DbSet<BudgetMonthLock> BudgetMonthLocks => Set<BudgetMonthLock>();

    public DbSet<BudgetMonthUnlockAudit> BudgetMonthUnlockAudits => Set<BudgetMonthUnlockAudit>();

    public DbSet<Asset> Assets => Set<Asset>();

    public DbSet<AssetDepositInterestAccrual> AssetDepositInterestAccruals => Set<AssetDepositInterestAccrual>();

    public DbSet<Obligation> Obligations => Set<Obligation>();

    public DbSet<ChequeBook> ChequeBooks => Set<ChequeBook>();

    public DbSet<ObligationReminderSchedule> ObligationReminderSchedules => Set<ObligationReminderSchedule>();

    public DbSet<ObligationReminderTrigger> ObligationReminderTriggers => Set<ObligationReminderTrigger>();

    public DbSet<NotificationOutboxMessage> NotificationOutboxMessages => Set<NotificationOutboxMessage>();

    public DbSet<WebhookSubscription> WebhookSubscriptions => Set<WebhookSubscription>();

    public DbSet<WebhookOutboxMessage> WebhookOutboxMessages => Set<WebhookOutboxMessage>();

    public DbSet<WebhookDeliveryLogEntry> WebhookDeliveryLogEntries => Set<WebhookDeliveryLogEntry>();

    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    public DbSet<CommodityQuote> CommodityQuotes => Set<CommodityQuote>();

    public DbSet<InflationIndexPoint> InflationIndexPoints => Set<InflationIndexPoint>();

    public DbSet<LedgerInvitation> LedgerInvitations => Set<LedgerInvitation>();

    public DbSet<LedgerExpenseShare> LedgerExpenseShares => Set<LedgerExpenseShare>();

    public DbSet<LedgerExpenseSettlement> LedgerExpenseSettlements => Set<LedgerExpenseSettlement>();

    public DbSet<LedgerCounterparty> LedgerCounterparties => Set<LedgerCounterparty>();

    public DbSet<CounterpartyLoanEntry> CounterpartyLoanEntries => Set<CounterpartyLoanEntry>();

    public DbSet<LedgerProject> LedgerProjects => Set<LedgerProject>();

    public DbSet<PlanningWishlistItem> PlanningWishlistItems => Set<PlanningWishlistItem>();

    public DbSet<LedgerFinancialSummary> LedgerFinancialSummaries => Set<LedgerFinancialSummary>();

    public DbSet<LedgerPayee> LedgerPayees => Set<LedgerPayee>();

    public DbSet<LedgerPayeeAlias> LedgerPayeeAliases => Set<LedgerPayeeAlias>();

    public DbSet<LedgerBulkEditSession> LedgerBulkEditSessions => Set<LedgerBulkEditSession>();

    public DbSet<LedgerBulkEditChange> LedgerBulkEditChanges => Set<LedgerBulkEditChange>();

    public DbSet<LedgerSavedSearchFilter> LedgerSavedSearchFilters => Set<LedgerSavedSearchFilter>();

    public DbSet<LedgerCustomFieldDefinition> LedgerCustomFieldDefinitions => Set<LedgerCustomFieldDefinition>();

    public DbSet<LedgerCustomFieldValue> LedgerCustomFieldValues => Set<LedgerCustomFieldValue>();

    /// <inheritdoc />
    protected override Assembly ConfigurationsAssembly => typeof(JanusDbContext).Assembly;

    /// <inheritdoc />
    protected override bool SkipSoftDeleteGlobalFilter(Type clrType) =>
        typeof(ILedgerScoped).IsAssignableFrom(clrType) || clrType == typeof(Account);

    protected sealed override void OnModelCreatingInternal(ModelBuilder modelBuilder)
    {
        base.OnModelCreatingInternal(modelBuilder);
        ConfigureJanusQueryFilters(modelBuilder);
        ConfigureAccountQueryFilter(modelBuilder);
    }

    private void ConfigureAccountQueryFilter(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>()
            .HasQueryFilter(a =>
                (CurrentLedgerId == null || a.LedgerId == CurrentLedgerId)
                && Microsoft.EntityFrameworkCore.EF.Property<DateTimeOffset?>(a, "DeletedAt") == null);
    }

    private void ConfigureJanusQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType is null)
                continue;

            if (typeof(ILedgerScoped).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(JanusDbContext).GetMethod(nameof(ApplyLedgerTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(this, [modelBuilder]);
            }
        }
    }

    private void ApplyLedgerTenantFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ILedgerScoped
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(e =>
                (CurrentLedgerId == null || e.LedgerId == CurrentLedgerId)
                && Microsoft.EntityFrameworkCore.EF.Property<DateTimeOffset?>(e, "DeletedAt") == null);
    }
}