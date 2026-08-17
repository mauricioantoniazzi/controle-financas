using ControleFinancas.Application.Queries.Transactions;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.ValueObjects;
using ControleFinancas.Infrastructure.Data.Context;
using ControleFinancas.Infrastructure.Data.Dapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace ControleFinancas.UnitTests.Infrastructure;

public class TransactionQueryTests
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=financas_db;Username=financas_user;Password=financas_password";

    [Fact]
    public async Task GetTransactionsQuery_WithAllNullFilters_ShouldExecuteWithoutPostgresException()
    {
        // Arrange
        var configSectionMock = new Mock<IConfigurationSection>();
        configSectionMock.Setup(x => x.Value).Returns(ConnectionString);

        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c.GetSection("ConnectionStrings"))
            .Returns(new ConfigurationSectionMock(ConnectionString));

        var connectionFactory = new NpgsqlSqlConnectionFactory(configurationMock.Object);
        var handler = new GetTransactionsQueryHandler(connectionFactory);

        // Seed an account, category and transaction
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        await using var context = new FinanceDbContext(options);
        var account = new Account("Conta Query Teste", AccountType.CheckingAccount, new Money(1000m));
        var category = new Category("Cat Query Teste", TransactionType.Expense);
        await context.Accounts.AddAsync(account);
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var transaction = new Transaction("Compra Query Teste", new Money(100m), TransactionType.Expense, DateTime.UtcNow, account.Id, category.Id);
        await context.Transactions.AddAsync(transaction);
        await context.SaveChangesAsync();

        // Act - Query with all filters null
        var allQuery = new GetTransactionsQuery();
        var allResults = await handler.Handle(allQuery, CancellationToken.None);

        // Act - Query with partial filters
        var partialQuery = new GetTransactionsQuery(
            AccountId: account.Id,
            Type: TransactionType.Expense,
            Status: TransactionStatus.Pending
        );
        var filteredResults = await handler.Handle(partialQuery, CancellationToken.None);

        // Assert
        allResults.Should().NotBeNull();
        filteredResults.Should().NotBeNull();
        filteredResults.Should().Contain(t => t.Id == transaction.Id);

        // Clean up
        context.Transactions.Remove(transaction);
        context.Accounts.Remove(account);
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

    private class ConfigurationSectionMock : IConfigurationSection
    {
        private readonly string _connectionString;

        public ConfigurationSectionMock(string connectionString)
        {
            _connectionString = connectionString;
        }

        public string? this[string key]
        {
            get => key == "DefaultConnection" ? _connectionString : string.Empty;
            set { }
        }

        public string Key => "ConnectionStrings";
        public string Path => "ConnectionStrings";
        public string? Value { get => _connectionString; set { } }

        public IEnumerable<IConfigurationSection> GetChildren() => Enumerable.Empty<IConfigurationSection>();
        public Microsoft.Extensions.Primitives.IChangeToken GetReloadToken() => throw new NotImplementedException();
        public IConfigurationSection GetSection(string key) => this;
    }
}
