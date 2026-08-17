using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ControleFinancas.UnitTests.Domain;

public class TransactionTests
{
    private readonly Guid _validAccountId = Guid.NewGuid();
    private readonly Guid _validCategoryId = Guid.NewGuid();

    [Fact]
    public void Constructor_WithValidPendingTransaction_ShouldInstantiateProperly()
    {
        // Arrange & Act
        var transaction = new Transaction(
            "Supermercado Mensal",
            new Money(450.75m),
            TransactionType.Expense,
            DateTime.UtcNow,
            _validAccountId,
            _validCategoryId,
            dueDate: DateTime.UtcNow.AddDays(5),
            notes: "Compras do mês",
            isCompleted: false
        );

        // Assert
        transaction.Description.Should().Be("Supermercado Mensal");
        transaction.Amount.Amount.Should().Be(450.75m);
        transaction.Type.Should().Be(TransactionType.Expense);
        transaction.Status.Should().Be(TransactionStatus.Pending);
        transaction.PaymentDate.Should().BeNull();
        transaction.Notes.Should().Be("Compras do mês");
    }

    [Fact]
    public void MarkAsCompleted_WhenPending_ShouldUpdateStatusAndPaymentDate()
    {
        // Arrange
        var transaction = new Transaction(
            "Aluguel",
            new Money(1500m),
            TransactionType.Expense,
            DateTime.UtcNow,
            _validAccountId,
            _validCategoryId
        );

        var paymentDate = DateTime.UtcNow;

        // Act
        transaction.MarkAsCompleted(paymentDate);

        // Assert
        transaction.Status.Should().Be(TransactionStatus.Completed);
        transaction.PaymentDate.Should().BeCloseTo(paymentDate, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void MarkAsCompleted_WhenAlreadyCompleted_ShouldThrowDomainException()
    {
        // Arrange
        var transaction = new Transaction(
            "Salário",
            new Money(5000m),
            TransactionType.Income,
            DateTime.UtcNow,
            _validAccountId,
            _validCategoryId,
            isCompleted: true
        );

        // Act
        var act = () => transaction.MarkAsCompleted();

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*já se encontra concluída*");
    }

    [Fact]
    public void Cancel_WhenPending_ShouldSetStatusToCancelled()
    {
        // Arrange
        var transaction = new Transaction(
            "Cinema",
            new Money(50m),
            TransactionType.Expense,
            DateTime.UtcNow,
            _validAccountId,
            _validCategoryId
        );

        // Act
        transaction.Cancel();

        // Assert
        transaction.Status.Should().Be(TransactionStatus.Cancelled);
    }
}
