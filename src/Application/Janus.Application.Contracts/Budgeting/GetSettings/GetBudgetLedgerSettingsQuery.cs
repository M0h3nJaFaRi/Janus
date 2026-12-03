using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GetSettings;

public sealed record GetBudgetLedgerSettingsQuery(Guid LedgerId) : IQuery<BudgetLedgerSettingsDto>;