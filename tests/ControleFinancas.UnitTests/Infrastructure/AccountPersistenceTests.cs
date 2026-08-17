using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.ValueObjects;
using ControleFinancas.Infrastructure.Data.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ControleFinancas.UnitTests.Infrastructure;

public class AccountPersistenceTests
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=financas_db;Username=financas_user;Password=financas_password";

    [Fact]
    public async Task SaveAccount_WithComplexProperties_ShouldPersistSuccessfullyInPostgreSQL()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<FinanceDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        await using var context = new FinanceDbContext(options);
        var initialMoney = new Money(1500.00m, "BRL");
        var account = new Account("Conta Teste Persistencia", AccountType.CheckingAccount, initialMoney);

        // Act
        await context.Accounts.AddAsync(account);
        var savedRows = await context.SaveChangesAsync();

        // Assert
        savedRows.Should().BeGreaterThan(0);

        var retrievedAccount = await context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == account.Id);
        retrievedAccount.Should().NotBeNull();
        retrievedAccount!.Name.Should().Be("Conta Teste Persistencia");
        retrievedAccount.InitialBalance.Amount.Should().Be(1500.00m);
        retrievedAccount.CurrentBalance.Amount.Should().Be(1500.00m);
        retrievedAccount.CurrentBalance.Currency.Should().Be("BRL");

        // Clean up
        context.Accounts.Remove(account);
        await context.SaveChangesAsync();
    }
}
