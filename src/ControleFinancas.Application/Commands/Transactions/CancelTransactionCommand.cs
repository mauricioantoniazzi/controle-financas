using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.Repositories;
using MediatR;

namespace ControleFinancas.Application.Commands.Transactions;

public record CancelTransactionCommand(Guid Id) : IRequest<TransactionDto>;

public class CancelTransactionCommandHandler : IRequestHandler<CancelTransactionCommand, TransactionDto>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelTransactionCommandHandler(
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

    public async Task<TransactionDto> Handle(CancelTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException("Transação", request.Id);

        var account = await _accountRepository.GetByIdAsync(transaction.AccountId, cancellationToken)
            ?? throw new EntityNotFoundException("Conta", transaction.AccountId);

        var category = await _categoryRepository.GetByIdAsync(transaction.CategoryId, cancellationToken)
            ?? throw new EntityNotFoundException("Categoria", transaction.CategoryId);

        var wasCompleted = transaction.Status == TransactionStatus.Completed;
        transaction.Cancel();

        // Estorno do saldo caso estivesse concluída
        if (wasCompleted)
        {
            if (transaction.Type == TransactionType.Expense)
            {
                account.Credit(transaction.Amount);
            }
            else if (transaction.Type == TransactionType.Income)
            {
                account.Debit(transaction.Amount);
            }

            _accountRepository.Update(account);
        }

        _transactionRepository.Update(transaction);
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
