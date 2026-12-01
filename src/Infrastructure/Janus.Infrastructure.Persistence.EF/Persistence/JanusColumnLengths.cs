namespace Janus.Infrastructure.Persistence.EF.Persistence;

/// <summary>
/// Standard string column caps for EF configurations (see <c>docs/ef-configuration-conventions.md</c>).
/// </summary>
internal static class JanusColumnLengths
{
    /// <summary>User-facing Persian (or mixed) free text.</summary>
    public const int PersianText = 500;

    /// <summary>English-only identifiers, codes, and technical labels.</summary>
    public const int EnglishText = 750;

    public const int Email = 320;
    public const int Phone = 20;
    public const int DisplayName = PersianText;
    public const int LedgerName = PersianText;
    public const int AccountCode = 50;
    public const int AccountName = PersianText;
    public const int CurrencyCode = 3;
    public const int PreferredLocale = 5;
    public const int EntityType = 100;
    public const int AuditAction = 50;
    public const int ChangeOperation = 20;
    public const int CorrelationId = 36;
}