using ControleFinancas.Application.Interfaces;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Infrastructure.Data.Context;
using ControleFinancas.Infrastructure.Data.Dapper;
using ControleFinancas.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ControleFinancas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        // EF Core
        services.AddDbContext<FinanceDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<FinanceDbContext>());

        // Repositories
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IGoalRepository, GoalRepository>();

        // Dapper Connection Factory
        services.AddScoped<ISqlConnectionFactory, NpgsqlSqlConnectionFactory>();

        return services;
    }
}
