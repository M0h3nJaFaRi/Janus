using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Ingestion.Enums;

namespace Janus.Application.Contracts.Ingestion.PreviewImport;

/// <summary>
/// Dry-run import; does not persist transactions.
/// </summary>
public sealed record PreviewLedgerImportCommand(
  Guid LedgerId,
  ImportFileFormatApi Format,
  ImportColumnMappingDto Mapping,
  byte[] FileContent,
  string DefaultCurrencyCode,
  bool AmountIsToman,
  ulong DefaultLiquidAccountId,
  ulong DefaultIncomeAccountId,
  ulong DefaultExpenseAccountId,
  Guid IdempotencyId) : IIdempotentCommand<ImportPreviewResultDto>;