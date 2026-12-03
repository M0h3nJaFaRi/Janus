using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.EmergencyFund;

public sealed record GetEmergencyFundStatusQuery(Guid LedgerId) : IQuery<EmergencyFundStatusDto>;