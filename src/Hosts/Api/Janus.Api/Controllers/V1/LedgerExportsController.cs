using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Reporting.Backup;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.Export.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/exports")]
public sealed class LedgerExportsController(IQueryBus queries, ICommandBus commands) : ControllerV1
{
    [HttpGet("full")]
    public async Task<IActionResult> FullExportAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] LedgerFullExportFormatApi format = LedgerFullExportFormatApi.Json,
        CancellationToken cancellationToken = default)
    {
        var file = await queries.SendAsync(new GetLedgerFullExportQuery(ledgerId, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost("encrypted-backup")]
    public async Task<IActionResult> EncryptedBackupAsync(
        [FromRoute] Guid ledgerId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new GenerateLedgerEncryptedBackupCommand(ledgerId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return File(result.EncryptedContent, result.ContentType, result.FileName);
    }
}