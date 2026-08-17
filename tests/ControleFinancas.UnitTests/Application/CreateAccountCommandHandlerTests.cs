using ControleFinancas.Application.Commands.Accounts;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace ControleFinancas.UnitTests.Application;

public class CreateAccountCommandHandlerTests
{
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateAccountCommandHandler _handler;

    public CreateAccountCommandHandlerTests()
    {
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateAccountCommandHandler(_accountRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldSaveAccountAndReturnDto()
    {
        // Arrange
        var command = new CreateAccountCommand("Banco do Brasil", AccountType.CheckingAccount, 1200m, "BRL");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Banco do Brasil");
        result.Type.Should().Be(AccountType.CheckingAccount);
        result.CurrentBalance.Should().Be(1200m);
        result.Currency.Should().Be("BRL");

        _accountRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
