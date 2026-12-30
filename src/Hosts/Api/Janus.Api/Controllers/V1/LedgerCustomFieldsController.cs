using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.CustomFields;
using Janus.Application.Contracts.CustomFields.Definitions;
using Janus.Application.Contracts.CustomFields.Enums;
using Janus.Application.Contracts.CustomFields.Values;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/custom-fields")]
public sealed class LedgerCustomFieldsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("definitions")]
    public async Task<IActionResult> ListDefinitionsAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] CustomFieldAppliesToApi? appliesTo,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new ListLedgerCustomFieldDefinitionsQuery(ledgerId, appliesTo),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("definitions")]
    public async Task<IActionResult> CreateDefinitionAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateCustomFieldDefinitionRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateLedgerCustomFieldDefinitionCommand(
                ledgerId,
                body.Name,
                body.ValueType,
                body.AppliesTo,
                body.SelectOptions ?? [],
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPut("definitions/{definitionId:guid}")]
    public async Task<IActionResult> UpdateDefinitionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid definitionId,
        [FromBody] UpdateCustomFieldDefinitionRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateLedgerCustomFieldDefinitionCommand(
                ledgerId,
                definitionId,
                body.Name,
                body.SelectOptions ?? [],
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("transactions/{transactionId:guid}/values")]
    public async Task<IActionResult> ListValuesForTransactionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid transactionId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new ListLedgerCustomFieldValuesForTransactionQuery(ledgerId, transactionId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("definitions/{definitionId:guid}/transactions/{transactionId:guid}/value")]
    public async Task<IActionResult> UpsertValueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid definitionId,
        [FromRoute] Guid transactionId,
        [FromBody] CustomFieldValuePayloadDto body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpsertLedgerCustomFieldValueCommand(ledgerId, definitionId, transactionId, body, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateCustomFieldDefinitionRequest(
        string Name,
        CustomFieldValueTypeApi ValueType,
        CustomFieldAppliesToApi AppliesTo,
        IReadOnlyList<string>? SelectOptions);

    public sealed record UpdateCustomFieldDefinitionRequest(
        string Name,
        IReadOnlyList<string>? SelectOptions);
}