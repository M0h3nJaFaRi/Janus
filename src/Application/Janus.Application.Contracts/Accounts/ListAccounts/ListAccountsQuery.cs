using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Accounts;

namespace Janus.Application.Contracts.Accounts.ListAccounts;

public sealed record ListAccountsQuery(Guid LedgerId) : IQuery<IReadOnlyList<AccountDto>>;