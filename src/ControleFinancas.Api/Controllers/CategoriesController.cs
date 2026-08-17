using ControleFinancas.Application.Commands.Categories;
using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Queries.Categories;
using Microsoft.AspNetCore.Mvc;

namespace ControleFinancas.Api.Controllers;

public class CategoriesController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyActive = true)
    {
        var result = await Mediator.Send(new GetCategoriesQuery(onlyActive));
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
    {
        var result = await Mediator.Send(command);
        return Created("", result);
    }
}
