using ControleFinancas.Application.Commands.Transactions;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace ControleFinancas.UnitTests.Application;

public class CreateTransactionCommandHandlerTests
{
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateTransactionCommandHandler _handler;

    public CreateTransactionCommandHandlerTests()
    {
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new CreateTransactionCommandHandler(
            _transactionRepositoryMock.Object,
            _accountRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task Handle_WhenAccountNotFound_ShouldThrowEntityNotFoundException()
    {
        // Arrange
        var command = new CreateTransactionCommand(
            "Mercado", 100m, TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid()
        );

        _accountRepositoryMock.Setup(r => r.GetByIdAsync(command.AccountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenCompletedExpense_ShouldDebitAccountBalanceAndSave()
    {
        // Arrange
        var account = new Account("Nubank", AccountType.CheckingAccount, new Money(500m));
        var category = new Category("Alimentação", TransactionType.Expense);

        var command = new CreateTransactionCommand(
            "Mercado Central",
            150m,
            TransactionType.Expense,
            DateTime.UtcNow,
            account.Id,
            category.Id,
            IsCompleted: true
        );

        _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        _categoryRepositoryMock.Setup(r => r.GetByIdAsync(category.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(TransactionStatus.Completed);
        account.CurrentBalance.Amount.Should().Be(350m); // 500 - 150

        _accountRepositoryMock.Verify(r => r.Update(account), Times.Once);
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
