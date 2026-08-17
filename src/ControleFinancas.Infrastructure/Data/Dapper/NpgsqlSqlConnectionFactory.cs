using System.Data;
using ControleFinancas.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace ControleFinancas.Infrastructure.Data.Dapper;

public class NpgsqlSqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public NpgsqlSqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public IDbConnection CreateConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
