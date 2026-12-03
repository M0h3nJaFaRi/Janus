namespace Janus.Api.Contracts.Ledgers;

/// <summary>
/// Body for <c>PATCH /ledgers/{ledgerId}</c>.
/// </summary>
public sealed record UpdateLedgerRequest(string Name, string? BaseCurrencyCode);