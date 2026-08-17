using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using ControleFinancas.Domain.Enums;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Reports;

public record GetFinancialSummaryQuery(int Year, int Month) : IRequest<FinancialSummaryDto>;

public class GetFinancialSummaryQueryHandler : IRequestHandler<GetFinancialSummaryQuery, FinancialSummaryDto>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetFinancialSummaryQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<FinancialSummaryDto> Handle(GetFinancialSummaryQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        var startDate = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1).AddTicks(-1);

        const string summarySql = """
            SELECT 
                COALESCE(SUM(CASE WHEN "Type" = 2 AND "Status" = 2 THEN "Amount_Amount" ELSE 0 END), 0) AS "TotalIncome",
                COALESCE(SUM(CASE WHEN "Type" = 1 AND "Status" = 2 THEN "Amount_Amount" ELSE 0 END), 0) AS "TotalExpense"
            FROM "Transactions"
            WHERE "Date" >= @StartDate AND "Date" <= @EndDate;
        """;

        var totals = await connection.QueryFirstOrDefaultAsync<dynamic>(summarySql, new { StartDate = startDate, EndDate = endDate });
        decimal totalIncome = totals?.TotalIncome != null ? (decimal)totals.TotalIncome : 0m;
        decimal totalExpense = totals?.TotalExpense != null ? (decimal)totals.TotalExpense : 0m;
        decimal netBalance = totalIncome - totalExpense;

        const string categorySql = """
            SELECT 
                c."Id" AS "CategoryId",
                c."Name" AS "CategoryName",
                c."Color" AS "CategoryColor",
                COALESCE(SUM(t."Amount_Amount"), 0) AS "TotalAmount"
            FROM "Transactions" t
            INNER JOIN "Categories" c ON t."CategoryId" = c."Id"
            WHERE t."Type" = 1 AND t."Status" = 2
              AND t."Date" >= @StartDate AND t."Date" <= @EndDate
            GROUP BY c."Id", c."Name", c."Color"
            ORDER BY "TotalAmount" DESC;
        """;

        var categoryRows = (await connection.QueryAsync<dynamic>(categorySql, new { StartDate = startDate, EndDate = endDate })).ToList();

        var categorySummaries = categoryRows.Select(row =>
        {
            decimal amount = (decimal)row.TotalAmount;
            double percentage = totalExpense > 0 ? (double)Math.Round((amount / totalExpense) * 100, 2) : 0;

            return new CategoryExpenseSummaryDto(
                (Guid)row.CategoryId,
                (string)row.CategoryName,
                (string?)row.CategoryColor,
                amount,
                percentage
            );
        }).ToList();

        return new FinancialSummaryDto(
            request.Year,
            request.Month,
            totalIncome,
            totalExpense,
            netBalance,
            categorySummaries
        );
    }
}
