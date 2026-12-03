namespace Janus.Api.Contracts.Ledgers;

/// <summary>
/// Body for <c>POST /ledgers</c>.
/// </summary>
public sealed record CreateLedgerRequest(string Name, string? BaseCurrencyCode);