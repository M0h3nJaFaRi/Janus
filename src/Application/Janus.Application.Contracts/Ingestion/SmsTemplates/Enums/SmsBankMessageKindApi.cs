namespace Janus.Application.Contracts.Ingestion.SmsTemplates.Enums;

/// <summary>API surface for <see cref="Janus.Domain.Models.Core.Aggregate.Ingestion.Enums.SmsBankMessageKind"/>.</summary>
public enum SmsBankMessageKindApi : byte
{
    Withdrawal = 0,
    Deposit = 1,
    Purchase = 2,
    Transfer = 3,
}