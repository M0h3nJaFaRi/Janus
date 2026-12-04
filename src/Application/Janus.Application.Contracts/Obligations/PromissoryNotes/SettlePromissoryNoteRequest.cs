namespace Janus.Application.Contracts.Obligations.PromissoryNotes;

public sealed record SettlePromissoryNoteRequest(
    DateOnly SettledOn,
    ulong LiquidAccountId,
    string? Memo);