using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Queries.Reports;
using Microsoft.AspNetCore.Mvc;

namespace ControleFinancas.Api.Controllers;

public class ReportsController : ApiControllerBase
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(FinancialSummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMonthlySummary([FromQuery] int? year, [FromQuery] int? month)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;
        var targetMonth = month ?? DateTime.UtcNow.Month;

        var result = await Mediator.Send(new GetFinancialSummaryQuery(targetYear, targetMonth));
        return Ok(result);
    }
}
