using ControleFinancas.Application.DTOs;
using ControleFinancas.Application.Interfaces;
using Dapper;
using MediatR;

namespace ControleFinancas.Application.Queries.Categories;

public record GetCategoriesQuery(bool OnlyActive = true) : IRequest<IEnumerable<CategoryDto>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IEnumerable<CategoryDto>>
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public GetCategoriesQueryHandler(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
            SELECT 
                "Id", 
                "Name", 
                "Type", 
                "Color", 
                "Icon", 
                "IsActive", 
                "CreatedAt"
            FROM "Categories"
            WHERE (@OnlyActive = FALSE OR "IsActive" = TRUE)
            ORDER BY "Name" ASC;
        """;

        return await connection.QueryAsync<CategoryDto>(sql, new { request.OnlyActive });
    }
}
