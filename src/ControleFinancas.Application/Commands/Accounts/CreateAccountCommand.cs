using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace ControleFinancas.Application.Commands.Accounts;

public record CreateAccountCommand(
    string Name,
    AccountType Type,
    decimal InitialBalance,
    string Currency = "BRL"
) : IRequest<AccountDto>;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome da conta é obrigatório.")
            .Length(3, 100).WithMessage("O nome da conta deve ter entre 3 e 100 caracteres.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tipo de conta inválido.");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("O saldo inicial não pode ser negativo.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("O código da moeda deve ter 3 caracteres (ex: BRL).");
    }
}

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, AccountDto>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAccountCommandHandler(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var initialMoney = new Money(request.InitialBalance, request.Currency);
        var account = new Account(request.Name, request.Type, initialMoney);

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountDto(
            account.Id,
            account.Name,
            account.Type,
            account.InitialBalance.Amount,
            account.CurrentBalance.Amount,
            account.CurrentBalance.Currency,
            account.IsActive,
            account.CreatedAt
        );
    }
}
