namespace Janus.Application.Contracts.Ingestion.CommitImport;

public sealed record ImportCommitResultDto(
  int CommittedCount,
  int SkippedDuplicateCount,
  int ErrorCount,
  IReadOnlyList<Guid> CreatedTransactionIds);