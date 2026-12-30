using Common.Framework.HealthChecks;
using Common.Infrastructure.Persistence.EF.DbContexts;
using Common.Infrastructure.Persistence.EF.UnitOfWork;
using Janus.Infrastructure.Persistence.EF.Configuration;
using Janus.Infrastructure.Persistence.EF.Configuration.Options;
using Janus.Infrastructure.Persistence.EF.Configuration.Validators;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Infrastructure.Persistence.EF.Health;
using Janus.Infrastructure.Persistence.EF.Interceptors;
using Janus.Infrastructure.Persistence.EF.Interceptors.Observability;
using Janus.Infrastructure.Persistence.EF.Observability;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers.Ports;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Application.Budgeting.Ports;
using Janus.Infrastructure.Persistence.EF.Read.Budgeting;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Repository;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformSync.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;
using Janus.Domain.Models.Core.Aggregate.Projects.Repository;
using Janus.Domain.Models.Core.Aggregate.Planning.Repository;
using Janus.Domain.Models.Core.Aggregate.Reporting.Repository;
using Janus.Application.Planning.Ports;
using Janus.Infrastructure.Persistence.EF.Read.Planning;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;
using Janus.Domain.Models.Core.Aggregate.Payees.Repository;
using Janus.Domain.Models.Core.Aggregate.SavedSearches.Repository;
using Janus.Application.LedgerTransactions.Ports;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;
using Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;
using Janus.Application.Reporting.Ports;
using Janus.Infrastructure.Persistence.EF.Read.Ledger;
using Janus.Infrastructure.Persistence.EF.Read.LedgerTransactions;
using Janus.Infrastructure.Persistence.EF.Read.Obligations;
using Janus.Infrastructure.Persistence.EF.Read.Reporting;
using Janus.Application.Obligations.Ports;
using Janus.Infrastructure.Persistence.EF.Tenancy;
using Janus.Infrastructure.Persistence.EF.UnitOfWorks;
using Framework;
using Framework.Configurations.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using System.Net.Mime;
using System.Reflection;
using System.Xml.Linq;

namespace Janus.Infrastructure.Persistence.EF;

/// <summary>
/// Registers Janus EF persistence implementations (UoW, interceptors; providers wired by host).
/// </summary>
public static class DependencyInjection
{
    private static readonly MySqlServerVersion DefaultServerVersion = new(new Version(8, 0, 36));

    /// <summary>
    /// Registers EF persistence, SlowQuery options, MySQL DbContexts from <c>Infrastructure:Databases</c>.
    /// </summary>
    public static IServiceCollection AddInfrastructureEf(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddJanusInterceptor(configuration)
                       .AddJanusDbContext(configuration)
                       .AddJanusUnitOfWork(configuration)
                       .AddJanusPersistenceObservability(configuration);
    }
    public static IHealthChecksBuilder RegisterEfDatabaseCheck(this IHealthChecksBuilder builder, IConfiguration configuration, params string[] databases)
    {
        var databaseOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>() ?? [];

        var registrations = databases.Length == 0 ? 
                            JanusDbContextRegistration.All : 
                            [.. JanusDbContextRegistration.All.Where(r => databases.Contains(r.ConfigurationKey, StringComparer.OrdinalIgnoreCase))];

        if (databases.Length > 0)
        {
            var unknown = databases.Except(JanusDbContextRegistration.All.Select(r => r.ConfigurationKey), StringComparer.OrdinalIgnoreCase).ToList();

            if (unknown.Count > 0)
                throw new ArgumentException($"Unknown database key(s): {string.Join(", ", unknown)}.", nameof(databases));
        }

        foreach (var registration in registrations)
        {
            if (!databaseOptions.TryGetValue(registration.ConfigurationKey, out var endpoint))
                throw new InvalidOperationException($"Missing database configuration '{registration.ConfigurationKey}' at {DatabaseOptions.SectionName}:{registration.ConfigurationKey}.");

            if (!endpoint.IsConfigured) continue;

            if (!typeof(DbContext).IsAssignableFrom(registration.ContextType))
                throw new ArgumentException($"'{registration.ContextType.Name}' is not a DbContext.", nameof(registration.ContextType));

            builder.AddDependencyHealthCheck(name: $"{registration.ConfigurationKey.ToLowerInvariant()}-db", 
                                             options: endpoint.Health, kindTag: HealthTags.Db, 
                                             factory: sp => new EfDatabaseHealthCheck(sp.GetRequiredService<IServiceScopeFactory>(), registration.ContextType, endpoint.Health));
        }

        return builder;
    }

    internal static IServiceCollection AddJanusUnitOfWork(this IServiceCollection services, IConfiguration configuration)
    {
        services.RemoveAll<IUnitOfWork>();

        services.AddScoped<EfUnitOfWork<JanusDbContext>>();

        services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();

        return services;
    }
    internal static IServiceCollection AddJanusDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();

        services.AddOptions<DatabaseOptions>()
                .Bind(configuration.GetSection(DatabaseOptions.SectionName))
                .ValidateOnStart();

        var databaseOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>() ?? [];

        foreach (var registration in JanusDbContextRegistration.All)
            RegisterMySqlDbContext(services, databaseOptions, registration);

        return services;
    }
    internal static IServiceCollection AddJanusInterceptor(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton<IValidateOptions<SlowQueryInterceptorOptions>, SlowQueryInterceptorOptionsValidator>();

        services.AddOptions<SlowQueryInterceptorOptions>()
                .Bind(configuration.GetSection(SlowQueryInterceptorOptions.SectionName))
                .ValidateOnStart();

        services.TryAddSingleton<SaveChangesMetricsInterceptor>();
        services.TryAddSingleton<CommandObservabilityInterceptor>();
        services.TryAddSingleton<ConnectionObservabilityInterceptor>();
        services.TryAddSingleton<TransactionObservabilityInterceptor>();
        services.TryAddSingleton<RowVersionSaveChangesInterceptor>();
        services.TryAddSingleton<AuditLogSaveChangesInterceptor>();
        services.TryAddSingleton<ChangeLogSaveChangesInterceptor>();
        services.TryAddSingleton<SoftDeleteSaveChangesInterceptor>();

        services.RemoveAll<ILedgerTenantContext>();
        services.AddScoped<ScopedLedgerTenantContext>();
        services.AddScoped<IScopedLedgerTenantContext>(sp => sp.GetRequiredService<ScopedLedgerTenantContext>());
        services.AddScoped<ILedgerTenantContext>(sp => sp.GetRequiredService<ScopedLedgerTenantContext>());

        services.AddScoped<ILedgerRepository, LedgerRepository>();
        services.AddScoped<ILedgerMemberRepository, LedgerMemberRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IJournalEntryRepository, JournalEntryRepository>();
        services.AddScoped<ILedgerTransactionRepository, LedgerTransactionRepository>();
        services.AddScoped<ILedgerInvitationRepository, LedgerInvitationRepository>();
        services.AddScoped<ILedgerExpenseShareRepository, LedgerExpenseShareRepository>();
        services.AddScoped<ILedgerExpenseSettlementRepository, LedgerExpenseSettlementRepository>();
        services.AddScoped<ILedgerCounterpartyRepository, LedgerCounterpartyRepository>();
        services.AddScoped<ICounterpartyLoanEntryRepository, CounterpartyLoanEntryRepository>();
        services.AddScoped<ILedgerProjectRepository, LedgerProjectRepository>();
        services.AddScoped<IPlanningWishlistRepository, PlanningWishlistRepository>();
        services.AddScoped<ILedgerFinancialSummaryRepository, LedgerFinancialSummaryRepository>();
        services.AddScoped<IPlanningInsightsReadModel, PlanningInsightsReadModel>();
        services.AddScoped<ILedgerPayeeRepository, LedgerPayeeRepository>();
        services.AddScoped<ILedgerBulkEditSessionRepository, LedgerBulkEditSessionRepository>();
        services.AddScoped<ILedgerSavedSearchFilterRepository, LedgerSavedSearchFilterRepository>();
        services.AddScoped<ILedgerTransactionSearchReadModel, LedgerTransactionSearchReadModel>();
        services.AddScoped<ITransactionCategoryRepository, TransactionCategoryRepository>();
        services.AddScoped<ITransactionTagRepository, TransactionTagRepository>();
        services.AddScoped<ILedgerCustomFieldDefinitionRepository, LedgerCustomFieldDefinitionRepository>();
        services.AddScoped<ILedgerCustomFieldValueRepository, LedgerCustomFieldValueRepository>();
        services.AddScoped<ILedgerTransactionClassificationRepository, LedgerTransactionClassificationRepository>();
        services.AddScoped<IImportProfileRepository, ImportProfileRepository>();
        services.AddScoped<IImportRowFingerprintRepository, ImportRowFingerprintRepository>();
        services.AddScoped<ISmsTemplatePackRepository, SmsTemplatePackRepository>();
        services.AddScoped<IIngestionRuleRepository, IngestionRuleRepository>();
        services.AddScoped<IIngestionRuleExecutionRepository, IngestionRuleExecutionRepository>();
        services.AddScoped<IIngestionRecurringSuggestionRepository, IngestionRecurringSuggestionRepository>();
        services.AddScoped<IReconciliationSessionRepository, ReconciliationSessionRepository>();
        services.AddScoped<IIngestionAnomalyFlagRepository, IngestionAnomalyFlagRepository>();
        services.AddScoped<IJanusUnitOfWork, JanusUnitOfWork>();
        services.TryAddScoped<IPostedJournalEntryReader, PostedJournalEntryReader>();
        services.AddScoped<ILedgerReportReadModel, LedgerReportReadModel>();
        services.AddScoped<ICustomReportReadModel, CustomReportReadModel>();
        services.AddScoped<Janus.Application.Assets.Ports.IInvestmentAnalyticsReadModel, Read.Assets.InvestmentAnalyticsReadModel>();
        services.AddScoped<IBudgetPeriodComparisonReadModel, BudgetPeriodComparisonReadModel>();
        services.AddScoped<ILedgerIdEnumerator, LedgerIdEnumerator>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBudgetLedgerSettingsRepository, BudgetLedgerSettingsRepository>();
        services.AddScoped<IBudgetPeriodRepository, BudgetPeriodRepository>();
        services.AddScoped<IBudgetCategoryAllocationRepository, BudgetCategoryAllocationRepository>();
        services.AddScoped<IBudgetEnvelopeRepository, BudgetEnvelopeRepository>();
        services.AddScoped<IBudgetEnvelopeFundingRepository, BudgetEnvelopeFundingRepository>();
        services.AddScoped<IBudgetSavingsGoalRepository, BudgetSavingsGoalRepository>();
        services.AddScoped<IBudgetGoalTemplateRepository, BudgetGoalTemplateRepository>();
        services.AddScoped<IBudgetGoalPeriodContributionRepository, BudgetGoalPeriodContributionRepository>();
        services.AddScoped<IBudgetRoundUpRuleRepository, BudgetRoundUpRuleRepository>();
        services.AddScoped<ILedgerRecurringRuleRepository, LedgerRecurringRuleRepository>();
        services.AddScoped<ILedgerRecurringOccurrenceRepository, LedgerRecurringOccurrenceRepository>();
        services.AddScoped<ILedgerLiabilityProfileRepository, LedgerLiabilityProfileRepository>();
        services.AddScoped<IBudgetMonthLockRepository, BudgetMonthLockRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssetDepositInterestAccrualRepository, AssetDepositInterestAccrualRepository>();
        services.AddScoped<IObligationRepository, ObligationRepository>();
        services.AddScoped<IChequeBookRepository, ChequeBookRepository>();
        services.AddScoped<IObligationReminderScheduleRepository, ObligationReminderScheduleRepository>();
        services.AddScoped<IObligationReminderTriggerRepository, ObligationReminderTriggerRepository>();
        services.AddScoped<IChangeLogRepository, ChangeLogRepository>();
        services.AddScoped<ILedgerSyncCursorRepository, LedgerSyncCursorRepository>();
        services.AddScoped<INotificationOutboxRepository, NotificationOutboxRepository>();
        services.AddScoped<IWebhookSubscriptionRepository, WebhookSubscriptionRepository>();
        services.AddScoped<IWebhookOutboxRepository, WebhookOutboxRepository>();
        services.AddScoped<IWebhookDeliveryLogRepository, WebhookDeliveryLogRepository>();
        services.AddScoped<IBudgetActivityReadModel, BudgetActivityReadModel>();
        services.AddScoped<ICashFlowForecastReadModel, CashFlowForecastReadModel>();
        services.AddScoped<INetWorthReadModel, NetWorthReadModel>();
        services.AddScoped<ITaxDeductibleExpenseReadModel, TaxDeductibleExpenseReadModel>();
        services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();
        services.AddScoped<ICommodityQuoteRepository, CommodityQuoteRepository>();
        services.AddScoped<IInflationIndexRepository, InflationIndexRepository>();

        return services;
    }
    internal static IServiceCollection AddJanusPersistenceObservability(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton<EfMetrics>();

        return services;
    }
    private static void RegisterMySqlDbContext(IServiceCollection services, DatabaseOptions databaseOptions, JanusDbContextRegistration.DbContextRegistration registration)
    {
        if (!databaseOptions.TryGetValue(registration.ConfigurationKey, out var endpoint))
            throw new InvalidOperationException($"Missing database configuration '{registration.ConfigurationKey}' at {DatabaseOptions.SectionName}:{registration.ConfigurationKey}.");

        var addMethod = typeof(DependencyInjection).GetMethod(nameof(AddMySqlDbContext), BindingFlags.NonPublic | BindingFlags.Static)!
                                                   .MakeGenericMethod(registration.ContextType);

        addMethod.Invoke(null, [services, endpoint]);
    }
    private static IServiceCollection AddMySqlDbContext<TContext>(this IServiceCollection services, DatabaseEndpointOptions endpoint)
    where TContext : BaseDbContext
    {
        var connectionString = endpoint.BuildMySqlConnectionString();
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<TContext>((sp, options) =>
        {
            options.UseMySql(connectionString, DefaultServerVersion, builder =>
            {
                builder.MigrationsAssembly(typeof(JanusDbContext).Assembly.GetName().Name);

                if (endpoint.CommandTimeoutSeconds is { } timeout)
                    builder.CommandTimeout(timeout);
            });

            options.AddInterceptors(sp.GetRequiredService<SaveChangesMetricsInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<CommandObservabilityInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<ConnectionObservabilityInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<TransactionObservabilityInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<RowVersionSaveChangesInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<AuditLogSaveChangesInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<ChangeLogSaveChangesInterceptor>());
            options.AddInterceptors(sp.GetRequiredService<SoftDeleteSaveChangesInterceptor>());
        });

        return services;
    }
}