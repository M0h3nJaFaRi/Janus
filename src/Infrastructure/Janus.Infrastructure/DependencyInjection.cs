using Common.Framework.HealthChecks;
using Janus.Application.Ingestion.Ports;
using Janus.Infrastructure.Ingestion;
using Janus.Application.Platform.Ports;
using Janus.Application.Reporting.Ports;
using Janus.Infrastructure.Ingestion;
using Janus.Infrastructure.Platform;
using Janus.Infrastructure.Reporting;
using Janus.Infrastructure.Reporting.Configuration;
using Janus.Infrastructure.Redis;
using Janus.Infrastructure.Redis.Configuration.Options;
using Janus.Infrastructure.Redis.Core;
using Janus.Infrastructure.Redis.Observability;
using Framework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Janus.Infrastructure;

/// <summary>
/// Registers Janus infrastructure services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Janus infrastructure including Redis-backed CQRS adapters.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJanusRedis(configuration);

        services.AddSingleton<ISpreadsheetTabularReader, SpreadsheetTabularReader>();
        services.AddSingleton<IPlatformCurrencyCatalog, PlatformCurrencyCatalog>();
        services.AddScoped<ISmsTemplatePackCatalog, SmsTemplatePackCatalog>();
        services.AddSingleton<IIngestionRuleExecutionRecorder, NoOpIngestionRuleExecutionRecorder>();
        services.AddSingleton<IPlatformMoneyFormatter, PlatformMoneyFormatter>();
        services.AddSingleton<INotificationChannelSender, LoggingNotificationChannelSender>();

        services.AddOptions<LedgerBackupOptions>()
            .Bind(configuration.GetSection(LedgerBackupOptions.SectionName));

        services.AddSingleton<IReportDocumentWriter, ReportDocumentWriter>();
        services.AddSingleton<ILedgerBackupEncryptor, LedgerBackupEncryptor>();
        services.AddSingleton<IBackupFileStore, FileSystemBackupFileStore>();

        return services;
    }
    public static IHealthChecksBuilder RegisterRedisHealthCheck(this IHealthChecksBuilder builder, IConfiguration configuration, string name = "redis")
    {
        var redis = configuration.GetSection(JanusRedisOptions.SectionName).Get<JanusRedisOptions>()
            ?? throw new InvalidOperationException($"Missing Redis configuration at {JanusRedisOptions.SectionName}.");

        return builder.AddDependencyHealthCheck(name, redis.Health, HealthTags.Redis, sp => new RedisHealthCheck(sp.GetRequiredService<IRedisCore>(), redis.Health));
    }
}
