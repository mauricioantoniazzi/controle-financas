using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ControleFinancas.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Constructor_WithValidAmountAndCurrency_ShouldCreateInstance()
    {
        // Act
        var money = new Money(150.50m, "BRL");

        // Assert
        money.Amount.Should().Be(150.50m);
        money.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Constructor_WithEmptyCurrency_ShouldThrowDomainException()
    {
        // Act
        var act = () => new Money(100m, "   ");

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*moeda*não pode ser vazia*");
    }

    [Fact]
    public void Add_WithSameCurrency_ShouldReturnSum()
    {
        // Arrange
        var m1 = new Money(100.50m, "BRL");
        var m2 = new Money(50.25m, "BRL");

        // Act
        var result = m1 + m2;

        // Assert
        result.Amount.Should().Be(150.75m);
        result.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Add_WithDifferentCurrency_ShouldThrowDomainException()
    {
        // Arrange
        var m1 = new Money(100m, "BRL");
        var m2 = new Money(100m, "USD");

        // Act
        var act = () => m1 + m2;

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*moedas distintas*");
    }

    [Fact]
    public void Subtract_WithSameCurrency_ShouldReturnDifference()
    {
        // Arrange
        var m1 = new Money(100m, "BRL");
        var m2 = new Money(40m, "BRL");

        // Act
        var result = m1 - m2;

        // Assert
        result.Amount.Should().Be(60m);
    }

    [Fact]
    public void Equality_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var m1 = new Money(100m, "BRL");
        var m2 = new Money(100m, "BRL");

        // Assert
        m1.Should().Be(m2);
        (m1 == m2).Should().BeTrue();
    }
}
