using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.GetInstallmentPlan;

public sealed record GetInstallmentPlanQuery(Guid LedgerId, Guid ObligationId) : IQuery<InstallmentPlanDto>;