using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.Repositories;
using MediatR;

namespace ControleFinancas.Application.Commands.Transactions;

public record CompleteTransactionCommand(Guid Id, DateTime? PaymentDate = null) : IRequest<TransactionDto>;

public class CompleteTransactionCommandHandler : IRequestHandler<CompleteTransactionCommand, TransactionDto>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteTransactionCommandHandler(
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

    public async Task<TransactionDto> Handle(CompleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException("Transação", request.Id);

        var account = await _accountRepository.GetByIdAsync(transaction.AccountId, cancellationToken)
            ?? throw new EntityNotFoundException("Conta", transaction.AccountId);

        var category = await _categoryRepository.GetByIdAsync(transaction.CategoryId, cancellationToken)
            ?? throw new EntityNotFoundException("Categoria", transaction.CategoryId);

        transaction.MarkAsCompleted(request.PaymentDate);

        if (transaction.Type == TransactionType.Expense)
        {
            account.Debit(transaction.Amount);
        }
        else if (transaction.Type == TransactionType.Income)
        {
            account.Credit(transaction.Amount);
        }

        _transactionRepository.Update(transaction);
        _accountRepository.Update(account);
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
