using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Accounts;

namespace Janus.Application.Contracts.Accounts.GetAccount;

public sealed record GetAccountQuery(Guid LedgerId, ulong AccountId) : IQuery<AccountDto>;