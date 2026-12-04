using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.BankGuarantees;

public sealed record ListBankGuaranteesQuery(Guid LedgerId) : IQuery<IReadOnlyList<BankGuaranteeDto>>;

public sealed record GetBankGuaranteeQuery(Guid LedgerId, Guid ObligationId) : IQuery<BankGuaranteeDto>;