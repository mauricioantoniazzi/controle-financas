using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Goals;

public record GetGoalsQuery(bool OnlyPending = false) : IRequest<IEnumerable<GoalDto>>;

public class GetGoalsQueryHandler : IRequestHandler<GetGoalsQuery, IEnumerable<GoalDto>>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetGoalsQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<GoalDto>> Handle(GetGoalsQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
            SELECT 
                "Id",
                "Title",
                "TargetAmount_Amount" AS "TargetAmount",
                "CurrentAmount_Amount" AS "CurrentAmount",
                "TargetAmount_Currency" AS "Currency",
                "TargetDate",
                "IsCompleted",
                CASE 
                    WHEN "TargetAmount_Amount" > 0 
                    THEN ROUND(("CurrentAmount_Amount" / "TargetAmount_Amount") * 100, 2)
                    ELSE 0 
                END AS "ProgressPercentage",
                "Description",
                "CreatedAt"
            FROM "Goals"
            WHERE (@OnlyPending = FALSE OR "IsCompleted" = FALSE)
            ORDER BY "TargetDate" ASC;
        """;

        return await connection.QueryAsync<GoalDto>(sql, new { request.OnlyPending });
    }
}
