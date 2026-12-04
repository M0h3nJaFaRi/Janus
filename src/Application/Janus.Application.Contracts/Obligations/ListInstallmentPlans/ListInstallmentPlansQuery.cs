using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ListInstallmentPlans;

public sealed record ListInstallmentPlansQuery(Guid LedgerId) : IQuery<IReadOnlyList<InstallmentPlanDto>>;