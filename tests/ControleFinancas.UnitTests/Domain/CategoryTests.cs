using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace ControleFinancas.UnitTests.Domain;

public class CategoryTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateCategory()
    {
        // Act
        var category = new Category("Alimentação", TransactionType.Expense, "#FF5733", "utensils");

        // Assert
        category.Id.Should().NotBeEmpty();
        category.Name.Should().Be("Alimentação");
        category.Type.Should().Be(TransactionType.Expense);
        category.Color.Should().Be("#FF5733");
        category.Icon.Should().Be("utensils");
        category.IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a")]
    public void Constructor_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Act
        var act = () => new Category(invalidName, TransactionType.Expense);

        // Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateProperties()
    {
        // Arrange
        var category = new Category("Lazer", TransactionType.Expense);

        // Act
        category.Update("Entretenimento", TransactionType.Expense, "#00FF00", "film");

        // Assert
        category.Name.Should().Be("Entretenimento");
        category.Color.Should().Be("#00FF00");
        category.Icon.Should().Be("film");
    }
}
