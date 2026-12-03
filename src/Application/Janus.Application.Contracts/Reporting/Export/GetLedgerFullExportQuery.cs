using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Reporting.Export.Enums;

namespace Janus.Application.Contracts.Reporting.Export;

/// <summary>PLT-04 full ledger export (JSON or Excel package).</summary>
public sealed record GetLedgerFullExportQuery(
    Guid LedgerId,
    LedgerFullExportFormatApi Format) : IQuery<ExportFileDto>;