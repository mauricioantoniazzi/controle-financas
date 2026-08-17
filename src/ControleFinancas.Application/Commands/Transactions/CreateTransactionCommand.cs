using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace ControleFinancas.Application.Commands.Transactions;

public record CreateTransactionCommand(
    string Description,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    Guid AccountId,
    Guid CategoryId,
    DateTime? DueDate = null,
    string? Notes = null,
    bool IsCompleted = false,
    string Currency = "BRL"
) : IRequest<TransactionDto>;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .Length(3, 150).WithMessage("A descrição deve ter entre 3 e 150 caracteres.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("O valor deve ser estritamente maior que zero.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tipo de transação inválido.");

        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage("A conta bancária/carteira deve ser informada.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("A categoria deve ser informada.");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("As observações devem ter no máximo 500 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}

public class CreateTransactionCommandHandler : IRequestHandler<CreateTransactionCommand, TransactionDto>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTransactionCommandHandler(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TransactionDto> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.AccountId, cancellationToken)
            ?? throw new EntityNotFoundException("Conta", request.AccountId);

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new EntityNotFoundException("Categoria", request.CategoryId);

        var money = new Money(request.Amount, request.Currency);

        var transaction = new Transaction(
            request.Description,
            money,
            request.Type,
            request.Date,
            account.Id,
            category.Id,
            request.DueDate,
            request.Notes,
            request.IsCompleted
        );

        // Atualização de saldo se já for criada como efetivada (Completed)
        if (request.IsCompleted)
        {
            if (request.Type == TransactionType.Expense)
            {
                account.Debit(money);
            }
            else if (request.Type == TransactionType.Income)
            {
                account.Credit(money);
            }

            _accountRepository.Update(account);
        }

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionDto(
            transaction.Id,
            transaction.Description,
            transaction.Amount.Amount,
            transaction.Amount.Currency,
            transaction.Type,
            transaction.Status,
            transaction.Date,
            transaction.DueDate,
            transaction.PaymentDate,
            account.Id,
            account.Name,
            category.Id,
            category.Name,
            transaction.Notes,
            transaction.CreatedAt
        );
    }
}
