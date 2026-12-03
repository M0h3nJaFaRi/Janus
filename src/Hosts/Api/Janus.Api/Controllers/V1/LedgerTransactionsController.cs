using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.LedgerTransactions;
using Janus.Api.Extensions;
using Janus.Application.Contracts.LedgerTransactions.GetLedgerTransaction;
using Janus.Application.Contracts.LedgerTransactions.ListLedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.RecordExpense;
using Janus.Application.Contracts.LedgerTransactions.RecordIncome;
using Janus.Application.Contracts.LedgerTransactions.RecordTransfer;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>
/// User-facing income, expense, and transfer flows (LED-02, LED-03).
/// </summary>
[ApiRoute("ledgers/{ledgerId:guid}/transactions")]
public sealed class LedgerTransactionsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
  [HttpGet]
  public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
  {
    var result = await queries.SendAsync(new ListLedgerTransactionsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
    return OkResponse(result);
  }

  [HttpGet("{transactionId:guid}")]
  public async Task<IActionResult> GetAsync(
    [FromRoute] Guid ledgerId,
    [FromRoute] Guid transactionId,
    CancellationToken cancellationToken)
  {
    var result = await queries.SendAsync(new GetLedgerTransactionQuery(ledgerId, transactionId), cancellationToken).ConfigureAwait(false);
    return OkResponse(result);
  }

  [HttpPost("income")]
  public async Task<IActionResult> RecordIncomeAsync(
    [FromRoute] Guid ledgerId,
    [FromBody] RecordIncomeRequest body,
    CancellationToken cancellationToken)
  {
    var idempotencyId = HttpContext.RequireIdempotencyId();
    var result = await commands.SendAsync(
      new RecordIncomeTransactionCommand(
        ledgerId,
        body.LiquidAccountId,
        body.IncomeAccountId,
        body.Amount,
        body.CurrencyCode,
        body.OccurredOn,
        body.Memo,
        idempotencyId),
      cancellationToken).ConfigureAwait(false);
    return CreatedResponse(result);
  }

  [HttpPost("expense")]
  public async Task<IActionResult> RecordExpenseAsync(
    [FromRoute] Guid ledgerId,
    [FromBody] RecordExpenseRequest body,
    CancellationToken cancellationToken)
  {
    var idempotencyId = HttpContext.RequireIdempotencyId();
    var result = await commands.SendAsync(
      new RecordExpenseTransactionCommand(
        ledgerId,
        body.LiquidAccountId,
        body.ExpenseAccountId,
        body.Amount,
        body.CurrencyCode,
        body.OccurredOn,
        body.Memo,
        idempotencyId),
      cancellationToken).ConfigureAwait(false);
    return CreatedResponse(result);
  }

  [HttpPost("transfer")]
  public async Task<IActionResult> RecordTransferAsync(
    [FromRoute] Guid ledgerId,
    [FromBody] RecordTransferRequest body,
    CancellationToken cancellationToken)
  {
    var idempotencyId = HttpContext.RequireIdempotencyId();
    var result = await commands.SendAsync(
      new RecordTransferTransactionCommand(
        ledgerId,
        body.FromAccountId,
        body.ToAccountId,
        body.Amount,
        body.CurrencyCode,
        body.ExchangeRate,
        body.OccurredOn,
        body.Memo,
        idempotencyId),
      cancellationToken).ConfigureAwait(false);
    return CreatedResponse(result);
  }
}