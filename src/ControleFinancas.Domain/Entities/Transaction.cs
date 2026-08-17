using ControleFinancas.Domain.Common;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;

namespace ControleFinancas.Domain.Entities;

public class Transaction : Entity, IAggregateRoot
{
    public string Description { get; private set; }
    public Money Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; }
    public DateTime Date { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? PaymentDate { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid CategoryId { get; private set; }
    public string? Notes { get; private set; }

    // EF Core constructor
    protected Transaction() : base()
    {
        Description = string.Empty;
        Amount = Money.Zero();
    }

    public Transaction(
        string description,
        Money amount,
        TransactionType type,
        DateTime date,
        Guid accountId,
        Guid categoryId,
        DateTime? dueDate = null,
        string? notes = null,
        bool isCompleted = false) : base()
    {
        ValidateDescription(description);
        ValidateAmount(amount);
        ValidateIds(accountId, categoryId);

        Description = description.Trim();
        Amount = amount;
        Type = type;
        Date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
        AccountId = accountId;
        CategoryId = categoryId;
        DueDate = dueDate.HasValue ? DateTime.SpecifyKind(dueDate.Value, DateTimeKind.Utc) : null;
        Notes = notes?.Trim();

        if (isCompleted)
        {
            Status = TransactionStatus.Completed;
            PaymentDate = DateTime.UtcNow;
        }
        else
        {
            Status = TransactionStatus.Pending;
            PaymentDate = null;
        }
    }

    public void MarkAsCompleted(DateTime? paymentDate = null)
    {
        if (Status == TransactionStatus.Completed)
            throw new DomainException("A transação já se encontra concluída.");

        if (Status == TransactionStatus.Cancelled)
            throw new DomainException("Não é possível concluir uma transação cancelada.");

        Status = TransactionStatus.Completed;
        PaymentDate = paymentDate.HasValue
            ? DateTime.SpecifyKind(paymentDate.Value, DateTimeKind.Utc)
            : DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void Cancel()
    {
        if (Status == TransactionStatus.Cancelled)
            throw new DomainException("A transação já está cancelada.");

        Status = TransactionStatus.Cancelled;
        SetUpdatedAt();
    }

    public void Update(
        string description,
        Money amount,
        DateTime date,
        Guid categoryId,
        DateTime? dueDate = null,
        string? notes = null)
    {
        if (Status == TransactionStatus.Cancelled)
            throw new DomainException("Não é possível alterar uma transação cancelada.");

        ValidateDescription(description);
        ValidateAmount(amount);
        if (categoryId == Guid.Empty)
            throw new DomainException("A categoria deve ser informada.");

        Description = description.Trim();
        Amount = amount;
        Date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
        CategoryId = categoryId;
        DueDate = dueDate.HasValue ? DateTime.SpecifyKind(dueDate.Value, DateTimeKind.Utc) : null;
        Notes = notes?.Trim();
        SetUpdatedAt();
    }

    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("A descrição da transação não pode ser vazia.");

        if (description.Trim().Length < 3 || description.Trim().Length > 150)
            throw new DomainException("A descrição da transação deve conter entre 3 e 150 caracteres.");
    }

    private static void ValidateAmount(Money amount)
    {
        if (amount == null || amount.Amount <= 0)
            throw new DomainException("O valor da transação deve ser estritamente maior que zero.");
    }

    private static void ValidateIds(Guid accountId, Guid categoryId)
    {
        if (accountId == Guid.Empty)
            throw new DomainException("A conta bancária/carteira deve ser informada.");

        if (categoryId == Guid.Empty)
            throw new DomainException("A categoria deve ser informada.");
    }
}
