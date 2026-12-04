namespace Janus.Application.Contracts.Obligations.IssuedCheques;

public sealed record ClearIssuedChequeRequest(DateOnly ClearedOn, ulong LiquidAccountId, string? Memo);