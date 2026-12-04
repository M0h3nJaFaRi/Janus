using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.Accounts;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Accounts.CreateAccount;
using Janus.Application.Contracts.Accounts.GetAccount;
using Janus.Application.Contracts.Accounts.ListAccounts;
using Janus.Application.Contracts.Accounts.SetBudgetParticipation;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>
/// Chart-of-accounts and LED-01 liquid accounts for a ledger.
/// </summary>
[ApiRoute("ledgers/{ledgerId:guid}/accounts")]
public sealed class LedgerAccountsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
  [HttpGet]
  public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
  {
    var result = await queries.SendAsync(new ListAccountsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
    return OkResponse(result);
  }

  [HttpGet("{accountId:long}")]
  public async Task<IActionResult> GetAsync(
    [FromRoute] Guid ledgerId,
    [FromRoute] long accountId,
    CancellationToken cancellationToken)
  {
    if (accountId < 0)
      return BadRequest();
    var result = await queries.SendAsync(new GetAccountQuery(ledgerId, (ulong)accountId), cancellationToken).ConfigureAwait(false);
    return OkResponse(result);
  }

  [HttpPost]
  public async Task<IActionResult> CreateAsync(
    [FromRoute] Guid ledgerId,
    [FromBody] CreateAccountRequest body,
    CancellationToken cancellationToken)
  {
    var idempotencyId = HttpContext.RequireIdempotencyId();
    var result = await commands.SendAsync(
      new CreateAccountCommand(
        ledgerId,
        body.Name,
        body.Type,
        body.LiquidKind,
        body.LiabilityKind,
        body.CurrencyCode,
        body.Code,
        body.BudgetParticipation,
        idempotencyId),
      cancellationToken).ConfigureAwait(false);
    return CreatedResponse(result);
  }

  [HttpPut("{accountId:long}/budget-participation")]
  public async Task<IActionResult> SetBudgetParticipationAsync(
    [FromRoute] Guid ledgerId,
    [FromRoute] long accountId,
    [FromBody] SetAccountBudgetParticipationRequest body,
    CancellationToken cancellationToken)
  {
    if (accountId < 0)
      return BadRequest();
    var idempotencyId = HttpContext.RequireIdempotencyId();
    var result = await commands.SendAsync(
      new SetAccountBudgetParticipationCommand(
        ledgerId,
        (ulong)accountId,
        body.Participation,
        idempotencyId),
      cancellationToken).ConfigureAwait(false);
    return OkResponse(result);
  }
}