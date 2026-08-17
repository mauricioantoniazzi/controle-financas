using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Accounts;

public record GetAccountByIdQuery(Guid Id) : IRequest<AccountDto?>;

public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDto?>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetAccountByIdQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<AccountDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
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
            WHERE "Id" = @Id
            LIMIT 1;
        """;

        return await connection.QueryFirstOrDefaultAsync<AccountDto>(sql, new { request.Id });
    }
}
