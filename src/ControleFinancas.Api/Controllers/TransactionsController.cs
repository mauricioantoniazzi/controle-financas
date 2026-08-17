using ControleFinancas.Application.Commands.Transactions;
using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Queries.Transactions;
using ControleFinancas.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ControleFinancas.Api.Controllers;

public class TransactionsController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] Guid? accountId,
        [FromQuery] Guid? categoryId,
        [FromQuery] TransactionType? type,
        [FromQuery] TransactionStatus? status)
    {
        var query = new GetTransactionsQuery(startDate, endDate, accountId, categoryId, type, status);
        var result = await Mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTransactionCommand command)
    {
        var result = await Mediator.Send(command);
        return Created("", result);
    }

    [HttpPut("{id:guid}/complete")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsCompleted(Guid id, [FromBody] CompleteTransactionRequest? request)
    {
        var command = new CompleteTransactionCommand(id, request?.PaymentDate);
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id:guid}/cancel")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var command = new CancelTransactionCommand(id);
        var result = await Mediator.Send(command);
        return Ok(result);
    }
}

public record CompleteTransactionRequest(DateTime? PaymentDate);
