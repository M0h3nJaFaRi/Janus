using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Accounts.Enums;
using Janus.Application.Contracts.LedgerCredit;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>
/// LED-12 credit card and BNPL liability posting.
/// </summary>
[ApiRoute("ledgers/{ledgerId:guid}/credit")]
public sealed class LedgerCreditController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("liability-profiles")]
    public async Task<IActionResult> ListProfilesAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerLiabilityProfilesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("liability-profiles")]
    public async Task<IActionResult> CreateProfileAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateLiabilityProfileRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateLedgerLiabilityProfileCommand(
                ledgerId,
                body.AccountId,
                body.Kind,
                body.PaymentReserveEnvelopeId,
                body.FeesInterestCategoryId,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPatch("liability-profiles/{profileId:guid}")]
    public async Task<IActionResult> UpdateProfileAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid profileId,
        [FromBody] UpdateLiabilityProfileRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateLedgerLiabilityProfileCommand(
                ledgerId,
                profileId,
                body.PaymentReserveEnvelopeId,
                body.FeesInterestCategoryId,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("purchases")]
    public async Task<IActionResult> RecordPurchaseAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RecordCreditPurchaseRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RecordCreditPurchaseCommand(
                ledgerId,
                body.LiabilityAccountId,
                body.ExpenseAccountId,
                body.Amount,
                body.CurrencyCode,
                body.OccurredOn,
                body.Memo,
                body.CategoryId,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPost("fees")]
    public async Task<IActionResult> RecordFeeAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RecordCreditFeeRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RecordCreditFeeCommand(
                ledgerId,
                body.LiabilityAccountId,
                body.ExpenseAccountId,
                body.Amount,
                body.CurrencyCode,
                body.OccurredOn,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPost("payments")]
    public async Task<IActionResult> RecordPaymentAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RecordLiabilityPaymentRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RecordLiabilityPaymentCommand(
                ledgerId,
                body.LiabilityAccountId,
                body.LiquidAccountId,
                body.Amount,
                body.CurrencyCode,
                body.OccurredOn,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    public sealed record CreateLiabilityProfileRequest(
        ulong AccountId,
        LiabilityAccountKindApi Kind,
        Guid? PaymentReserveEnvelopeId,
        Guid? FeesInterestCategoryId);

    public sealed record UpdateLiabilityProfileRequest(Guid? PaymentReserveEnvelopeId, Guid? FeesInterestCategoryId);

    public sealed record RecordCreditPurchaseRequest(
        ulong LiabilityAccountId,
        ulong ExpenseAccountId,
        decimal Amount,
        string CurrencyCode,
        DateOnly OccurredOn,
        string? Memo,
        Guid? CategoryId);

    public sealed record RecordCreditFeeRequest(
        ulong LiabilityAccountId,
        ulong ExpenseAccountId,
        decimal Amount,
        string CurrencyCode,
        DateOnly OccurredOn,
        string? Memo);

    public sealed record RecordLiabilityPaymentRequest(
        ulong LiabilityAccountId,
        ulong LiquidAccountId,
        decimal Amount,
        string CurrencyCode,
        DateOnly OccurredOn,
        string? Memo);
}