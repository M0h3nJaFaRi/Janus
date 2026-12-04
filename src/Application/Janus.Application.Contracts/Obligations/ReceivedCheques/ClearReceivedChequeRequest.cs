namespace Janus.Application.Contracts.Obligations.ReceivedCheques;

public sealed record ClearReceivedChequeRequest(DateOnly ClearedOn, ulong LiquidAccountId, string? Memo);