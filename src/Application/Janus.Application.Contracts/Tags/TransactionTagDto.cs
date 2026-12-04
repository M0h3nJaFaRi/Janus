namespace Janus.Application.Contracts.Tags;

public sealed record TransactionTagDto(Guid Id, Guid LedgerId, string Name, bool IsTaxDeductible);