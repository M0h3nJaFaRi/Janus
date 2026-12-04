namespace Janus.Application.Contracts.Obligations.CashFlow;

public sealed record RasGiriSelectedRequest(DateOnly ReferenceOn, IReadOnlyList<Guid> ObligationIds);