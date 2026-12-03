using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ingestion;
using Janus.Application.Contracts.Ingestion.CommitImport;
using Janus.Application.Contracts.Ingestion.Enums;
using Janus.Application.Contracts.Ingestion.PreviewImport;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/imports")]
public sealed class LedgerImportsController(ICommandBus commands) : ControllerV1
{
    [HttpPost("preview")]
  public async Task<IActionResult> PreviewAsync(
        [FromRoute] Guid ledgerId,
        [FromForm] ImportUploadRequest form,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var content = await ReadFileAsync(form.File, cancellationToken).ConfigureAwait(false);
        var mapping = form.ToMapping();

        var result = await commands.SendAsync(
            new PreviewLedgerImportCommand(
                ledgerId,
                form.Format,
                mapping,
                content,
                form.DefaultCurrencyCode,
                form.AmountIsToman,
                form.DefaultLiquidAccountId,
                form.DefaultIncomeAccountId,
                form.DefaultExpenseAccountId,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);

        return OkResponse(result);
    }

    [HttpPost("commit")]
    public async Task<IActionResult> CommitAsync(
        [FromRoute] Guid ledgerId,
        [FromForm] ImportUploadRequest form,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var content = await ReadFileAsync(form.File, cancellationToken).ConfigureAwait(false);
        var mapping = form.ToMapping();

        var result = await commands.SendAsync(
            new CommitLedgerImportCommand(
                ledgerId,
                form.Format,
                mapping,
                content,
                form.DefaultCurrencyCode,
                form.AmountIsToman,
                form.DefaultLiquidAccountId,
                form.DefaultIncomeAccountId,
                form.DefaultExpenseAccountId,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);

        return OkResponse(result);
    }

    private static async Task<byte[]> ReadFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken).ConfigureAwait(false);
        return ms.ToArray();
    }

    public sealed class ImportUploadRequest
    {
        public IFormFile File { get; init; } = null!;

        public ImportFileFormatApi Format { get; init; }

        public string DefaultCurrencyCode { get; init; } = "IRR";

        public bool AmountIsToman { get; init; }

        public ulong DefaultLiquidAccountId { get; init; }

        public ulong DefaultIncomeAccountId { get; init; }

        public ulong DefaultExpenseAccountId { get; init; }

        public string DateColumn { get; init; } = null!;

        public string AmountColumn { get; init; } = null!;

        public string MemoColumn { get; init; } = null!;

        public string? KindColumn { get; init; }

        public string? LiquidAccountCodeColumn { get; init; }

        public string? CategoryNameColumn { get; init; }

        public ImportColumnMappingDto ToMapping() =>
            new(DateColumn, AmountColumn, MemoColumn, KindColumn, LiquidAccountCodeColumn, CategoryNameColumn);
    }
}