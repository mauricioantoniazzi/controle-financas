using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ControleFinancas.UnitTests.Domain;

public class AccountTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateAccount()
    {
        // Arrange & Act
        var account = new Account("Nubank Corrente", AccountType.CheckingAccount, new Money(500m));

        // Assert
        account.Id.Should().NotBeEmpty();
        account.Name.Should().Be("Nubank Corrente");
        account.Type.Should().Be(AccountType.CheckingAccount);
        account.CurrentBalance.Amount.Should().Be(500m);
        account.IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]
    public void Constructor_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Act
        var act = () => new Account(invalidName, AccountType.CheckingAccount, new Money(100m));

        // Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Credit_WithValidAmount_ShouldIncreaseBalance()
    {
        // Arrange
        var account = new Account("Inter", AccountType.CheckingAccount, new Money(1000m));

        // Act
        account.Credit(new Money(250m));

        // Assert
        account.CurrentBalance.Amount.Should().Be(1250m);
    }

    [Fact]
    public void Credit_WithZeroOrNegativeAmount_ShouldThrowDomainException()
    {
        // Arrange
        var account = new Account("Inter", AccountType.CheckingAccount, new Money(1000m));

        // Act
        var act = () => account.Credit(new Money(0m));

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*estritamente positivo*");
    }

    [Fact]
    public void Debit_WithSufficientBalance_ShouldDecreaseBalance()
    {
        // Arrange
        var account = new Account("Inter", AccountType.CheckingAccount, new Money(1000m));

        // Act
        account.Debit(new Money(300m));

        // Assert
        account.CurrentBalance.Amount.Should().Be(700m);
    }

    [Fact]
    public void Debit_WithInsufficientBalance_ShouldThrowInsufficientBalanceException()
    {
        // Arrange
        var account = new Account("Inter", AccountType.CheckingAccount, new Money(100m));

        // Act
        var act = () => account.Debit(new Money(200m));

        // Assert
        act.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var account = new Account("Inter", AccountType.CheckingAccount, new Money(100m));

        // Act
        account.Deactivate();

        // Assert
        account.IsActive.Should().BeFalse();
    }
}
