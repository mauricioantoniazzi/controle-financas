using System.Text;
using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using ControleFinancas.Domain.Enums;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Transactions;

public record GetTransactionsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    Guid? AccountId = null,
    Guid? CategoryId = null,
    TransactionType? Type = null,
    TransactionStatus? Status = null
) : IRequest<IEnumerable<TransactionDto>>;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, IEnumerable<TransactionDto>>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetTransactionsQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sqlBuilder = new StringBuilder("""
            SELECT 
                t."Id",
                t."Description",
                t."Amount_Amount" AS "Amount",
                t."Amount_Currency" AS "Currency",
                t."Type",
                t."Status",
                t."Date",
                t."DueDate",
                t."PaymentDate",
                t."AccountId",
                a."Name" AS "AccountName",
                t."CategoryId",
                c."Name" AS "CategoryName",
                t."Notes",
                t."CreatedAt"
            FROM "Transactions" t
            INNER JOIN "Accounts" a ON t."AccountId" = a."Id"
            INNER JOIN "Categories" c ON t."CategoryId" = c."Id"
            WHERE 1=1
        """);

        var parameters = new DynamicParameters();

        if (request.StartDate.HasValue)
        {
            sqlBuilder.Append(" AND t.\"Date\" >= @StartDate");
            parameters.Add("StartDate", DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc));
        }

        if (request.EndDate.HasValue)
        {
            sqlBuilder.Append(" AND t.\"Date\" <= @EndDate");
            parameters.Add("EndDate", DateTime.SpecifyKind(request.EndDate.Value, DateTimeKind.Utc));
        }

        if (request.AccountId.HasValue && request.AccountId != Guid.Empty)
        {
            sqlBuilder.Append(" AND t.\"AccountId\" = @AccountId");
            parameters.Add("AccountId", request.AccountId.Value);
        }

        if (request.CategoryId.HasValue && request.CategoryId != Guid.Empty)
        {
            sqlBuilder.Append(" AND t.\"CategoryId\" = @CategoryId");
            parameters.Add("CategoryId", request.CategoryId.Value);
        }

        if (request.Type.HasValue)
        {
            sqlBuilder.Append(" AND t.\"Type\" = @Type");
            parameters.Add("Type", (int)request.Type.Value);
        }

        if (request.Status.HasValue)
        {
            sqlBuilder.Append(" AND t.\"Status\" = @Status");
            parameters.Add("Status", (int)request.Status.Value);
        }

        sqlBuilder.Append(" ORDER BY t.\"Date\" DESC, t.\"CreatedAt\" DESC;");

        return await connection.QueryAsync<TransactionDto>(sqlBuilder.ToString(), parameters);
    }
}
