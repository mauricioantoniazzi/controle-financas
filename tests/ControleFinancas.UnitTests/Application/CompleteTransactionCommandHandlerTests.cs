using ControleFinancas.Application.Commands.Transactions;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace ControleFinancas.UnitTests.Application;

public class CompleteTransactionCommandHandlerTests
{
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CompleteTransactionCommandHandler _handler;

    public CompleteTransactionCommandHandlerTests()
    {
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new CompleteTransactionCommandHandler(
            _transactionRepositoryMock.Object,
            _accountRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task Handle_WhenCompletingPendingExpense_ShouldDebitBalanceAndSetStatusCompleted()
    {
        // Arrange
        var account = new Account("Itaú", AccountType.CheckingAccount, new Money(1000m));
        var category = new Category("Contas Fixas", TransactionType.Expense);
        var transaction = new Transaction(
            "Internet Fibra",
            new Money(120m),
            TransactionType.Expense,
            DateTime.UtcNow,
            account.Id,
            category.Id,
            isCompleted: false
        );

        _transactionRepositoryMock.Setup(r => r.GetByIdAsync(transaction.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        _categoryRepositoryMock.Setup(r => r.GetByIdAsync(category.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        var command = new CompleteTransactionCommand(transaction.Id);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().Be(TransactionStatus.Completed);
        account.CurrentBalance.Amount.Should().Be(880m); // 1000 - 120

        _transactionRepositoryMock.Verify(r => r.Update(transaction), Times.Once);
        _accountRepositoryMock.Verify(r => r.Update(account), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
