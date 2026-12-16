namespace Janus.Application.Contracts.Ledger.Payees;

public sealed record LedgerPayeeDto(Guid Id, Guid LedgerId, string DisplayName);

public sealed record LedgerPayeeAliasDto(Guid Id, Guid LedgerId, Guid LedgerPayeeId, string AliasText);

public sealed record PayeeAliasSuggestionDto(string AliasText, int OccurrenceCount, Guid? SuggestedLedgerPayeeId);

public sealed record ResolvePayeeDisplayDto(string? OriginalMemo, string? DisplayName);