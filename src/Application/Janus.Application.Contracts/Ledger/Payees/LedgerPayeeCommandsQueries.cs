using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ledger.Payees;

public sealed record CreateLedgerPayeeCommand(Guid LedgerId, string DisplayName, Guid IdempotencyId)
    : ICommand<LedgerPayeeDto>;

public sealed record AddLedgerPayeeAliasCommand(
    Guid LedgerId,
    Guid LedgerPayeeId,
    string AliasText,
    Guid IdempotencyId) : ICommand<LedgerPayeeAliasDto>;

public sealed record ListLedgerPayeesQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerPayeeDto>>;

public sealed record ListPayeeAliasSuggestionsQuery(Guid LedgerId, int MaxSuggestions = 50)
    : IQuery<IReadOnlyList<PayeeAliasSuggestionDto>>;

public sealed record ResolvePayeeDisplayQuery(Guid LedgerId, string? Memo) : IQuery<ResolvePayeeDisplayDto>;