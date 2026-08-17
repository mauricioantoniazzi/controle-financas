using ControleFinancas.Application.Commands.Goals;
using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Queries.Goals;
using Microsoft.AspNetCore.Mvc;

namespace ControleFinancas.Api.Controllers;

public class GoalsController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GoalDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyPending = false)
    {
        var result = await Mediator.Send(new GetGoalsQuery(onlyPending));
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GoalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateGoalCommand command)
    {
        var result = await Mediator.Send(command);
        return Created("", result);
    }

    [HttpPost("{id:guid}/deposit")]
    [ProducesResponseType(typeof(GoalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deposit(Guid id, [FromBody] DepositRequest request)
    {
        var command = new DepositToGoalCommand(id, request.Amount, request.Currency ?? "BRL");
        var result = await Mediator.Send(command);
        return Ok(result);
    }
}

public record DepositRequest(decimal Amount, string? Currency = "BRL");
