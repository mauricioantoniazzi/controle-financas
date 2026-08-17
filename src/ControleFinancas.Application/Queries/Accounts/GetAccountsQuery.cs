using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Accounts;

public record GetAccountsQuery(bool OnlyActive = true) : IRequest<IEnumerable<AccountDto>>;

public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQuery, IEnumerable<AccountDto>>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetAccountsQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<AccountDto>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
            SELECT 
                "Id", 
                "Name", 
                "Type", 
                "InitialBalance_Amount" AS "InitialBalance", 
                "CurrentBalance_Amount" AS "CurrentBalance", 
                "CurrentBalance_Currency" AS "Currency", 
                "IsActive", 
                "CreatedAt"
            FROM "Accounts"
            WHERE (@OnlyActive = FALSE OR "IsActive" = TRUE)
            ORDER BY "Name" ASC;
        """;

        return await connection.QueryAsync<AccountDto>(sql, new { request.OnlyActive });
    }
}
