using Janus.Infrastructure.Persistence.EF.Configuration.Options;
using Janus.Scheduler.Configuration;
using Janus.Scheduler.Jobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Janus.Scheduler;

/// <summary>
/// Quartz and job registration for the Scheduler host.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Quartz.NET and the ledger integrity verification job.
    /// </summary>
    public static IServiceCollection AddJanusSchedulerJobs(this IServiceCollection services, IConfiguration configuration)
    {
        var integrityOptions = configuration.GetSection(LedgerIntegrityJobOptions.SectionName).Get<LedgerIntegrityJobOptions>()
            ?? new LedgerIntegrityJobOptions();
        var backupOptions = configuration.GetSection(LedgerEncryptedBackupJobOptions.SectionName).Get<LedgerEncryptedBackupJobOptions>()
            ?? new LedgerEncryptedBackupJobOptions();
        var recurringOptions = configuration.GetSection(RecurringMaterializationJobOptions.SectionName).Get<RecurringMaterializationJobOptions>()
            ?? new RecurringMaterializationJobOptions();
        var obligationReminderOptions = configuration.GetSection(ObligationReminderJobOptions.SectionName).Get<ObligationReminderJobOptions>()
            ?? new ObligationReminderJobOptions();
        var notificationOutboxOptions = configuration.GetSection(NotificationOutboxJobOptions.SectionName).Get<NotificationOutboxJobOptions>()
            ?? new NotificationOutboxJobOptions();
        var webhookOutboxOptions = configuration.GetSection(WebhookOutboxJobOptions.SectionName).Get<WebhookOutboxJobOptions>()
            ?? new WebhookOutboxJobOptions();
        var depositInterestOptions = configuration.GetSection(DepositInterestAccrualJobOptions.SectionName).Get<DepositInterestAccrualJobOptions>()
            ?? new DepositInterestAccrualJobOptions();
        var financialSummaryOptions = configuration.GetSection(FinancialSummaryJobOptions.SectionName).Get<FinancialSummaryJobOptions>()
            ?? new FinancialSummaryJobOptions();

        var quartzOptions = configuration.GetSection(QuartzSchedulerOptions.SectionName).Get<QuartzSchedulerOptions>()
            ?? new QuartzSchedulerOptions();

        services.AddOptions<LedgerIntegrityJobOptions>()
            .Bind(configuration.GetSection(LedgerIntegrityJobOptions.SectionName));
        services.AddOptions<LedgerEncryptedBackupJobOptions>()
            .Bind(configuration.GetSection(LedgerEncryptedBackupJobOptions.SectionName));
        services.AddOptions<RecurringMaterializationJobOptions>()
            .Bind(configuration.GetSection(RecurringMaterializationJobOptions.SectionName));
        services.AddOptions<ObligationReminderJobOptions>()
            .Bind(configuration.GetSection(ObligationReminderJobOptions.SectionName));
        services.AddOptions<NotificationOutboxJobOptions>()
            .Bind(configuration.GetSection(NotificationOutboxJobOptions.SectionName));
        services.AddOptions<WebhookOutboxJobOptions>()
            .Bind(configuration.GetSection(WebhookOutboxJobOptions.SectionName));
        services.AddOptions<DepositInterestAccrualJobOptions>()
            .Bind(configuration.GetSection(DepositInterestAccrualJobOptions.SectionName));
        services.AddOptions<FinancialSummaryJobOptions>()
            .Bind(configuration.GetSection(FinancialSummaryJobOptions.SectionName));

        services.AddQuartz(q =>
        {
            q.SchedulerId = "Janus.Scheduler";
            q.SchedulerName = "Janus Scheduler";

            if (quartzOptions.UsePersistentStore)
            {
                var databaseOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>() ?? [];
                if (!databaseOptions.TryGetValue("Janus", out var endpoint) || !endpoint.IsConfigured)
                    throw new InvalidOperationException(
                        $"Persistent Quartz store requires configured database at {DatabaseOptions.SectionName}:Janus.");

                q.UsePersistentStore(store =>
                {
                    store.UseProperties = true;
                    store.RetryInterval = TimeSpan.FromSeconds(15);
                    store.UseMySqlConnector(mySql =>
                    {
                        mySql.ConnectionString = endpoint.BuildMySqlConnectionString();
                        mySql.TablePrefix = "QRTZ_";
                    });
                });
            }

            if (integrityOptions.Enabled)
            {
                q.AddJob<LedgerIntegrityVerificationJob>(opts => opts
                    .WithIdentity(LedgerIntegrityVerificationJob.JobIdentity)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(LedgerIntegrityVerificationJob.JobIdentity)
                    .WithIdentity(LedgerIntegrityVerificationJob.TriggerIdentity)
                    .WithCronSchedule(integrityOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (backupOptions.Enabled)
            {
                q.AddJob<LedgerEncryptedBackupJob>(opts => opts
                    .WithIdentity(LedgerEncryptedBackupJob.JobIdentity)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(LedgerEncryptedBackupJob.JobIdentity)
                    .WithIdentity(LedgerEncryptedBackupJob.TriggerIdentity)
                    .WithCronSchedule(backupOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (recurringOptions.Enabled)
            {
                q.AddJob<RecurringMaterializationJob>(opts => opts
                    .WithIdentity(RecurringMaterializationJob.JobIdentity)
                    .UsingJobData("lockSeconds", recurringOptions.LockSeconds)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(RecurringMaterializationJob.JobIdentity)
                    .WithIdentity(RecurringMaterializationJob.TriggerIdentity)
                    .WithCronSchedule(recurringOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (obligationReminderOptions.Enabled)
            {
                q.AddJob<ObligationReminderDispatchJob>(opts => opts
                    .WithIdentity(ObligationReminderDispatchJob.JobIdentity)
                    .UsingJobData("lockSeconds", obligationReminderOptions.LockSeconds)
                    .UsingJobData("batchSize", obligationReminderOptions.BatchSize)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(ObligationReminderDispatchJob.JobIdentity)
                    .WithIdentity(ObligationReminderDispatchJob.TriggerIdentity)
                    .WithCronSchedule(obligationReminderOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (notificationOutboxOptions.Enabled)
            {
                q.AddJob<NotificationOutboxDispatcherJob>(opts => opts
                    .WithIdentity(NotificationOutboxDispatcherJob.JobIdentity)
                    .UsingJobData("lockSeconds", notificationOutboxOptions.LockSeconds)
                    .UsingJobData("batchSize", notificationOutboxOptions.BatchSize)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(NotificationOutboxDispatcherJob.JobIdentity)
                    .WithIdentity(NotificationOutboxDispatcherJob.TriggerIdentity)
                    .WithCronSchedule(notificationOutboxOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (webhookOutboxOptions.Enabled)
            {
                q.AddJob<WebhookOutboxDispatcherJob>(opts => opts
                    .WithIdentity(WebhookOutboxDispatcherJob.JobIdentity)
                    .UsingJobData("lockSeconds", webhookOutboxOptions.LockSeconds)
                    .UsingJobData("batchSize", webhookOutboxOptions.BatchSize)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(WebhookOutboxDispatcherJob.JobIdentity)
                    .WithIdentity(WebhookOutboxDispatcherJob.TriggerIdentity)
                    .WithCronSchedule(webhookOutboxOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (depositInterestOptions.Enabled)
            {
                q.AddJob<DepositInterestAccrualJob>(opts => opts
                    .WithIdentity(DepositInterestAccrualJob.JobIdentity)
                    .UsingJobData("lockSeconds", depositInterestOptions.LockSeconds)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(DepositInterestAccrualJob.JobIdentity)
                    .WithIdentity(DepositInterestAccrualJob.TriggerIdentity)
                    .WithCronSchedule(depositInterestOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }

            if (financialSummaryOptions.Enabled)
            {
                q.AddJob<FinancialSummaryGenerationJob>(opts => opts
                    .WithIdentity(FinancialSummaryGenerationJob.JobIdentity)
                    .UsingJobData("lockSeconds", financialSummaryOptions.LockSeconds)
                    .StoreDurably());

                q.AddTrigger(opts => opts
                    .ForJob(FinancialSummaryGenerationJob.JobIdentity)
                    .WithIdentity(FinancialSummaryGenerationJob.TriggerIdentity)
                    .WithCronSchedule(financialSummaryOptions.CronUtc, x => x.InTimeZone(TimeZoneInfo.Utc)));
            }
        });

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        return services;
    }
}