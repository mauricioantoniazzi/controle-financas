using ControleFinancas.Domain.Common;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;

namespace ControleFinancas.Domain.Entities;

public class Account : Entity, IAggregateRoot
{
    public string Name { get; private set; }
    public AccountType Type { get; private set; }
    public Money InitialBalance { get; private set; }
    public Money CurrentBalance { get; private set; }
    public bool IsActive { get; private set; }

    // EF Core parameterless constructor
    protected Account() : base()
    {
        Name = string.Empty;
        InitialBalance = Money.Zero();
        CurrentBalance = Money.Zero();
    }

    public Account(string name, AccountType type, Money initialBalance) : base()
    {
        ValidateName(name);

        Name = name.Trim();
        Type = type;
        InitialBalance = initialBalance ?? throw new DomainException("O saldo inicial não pode ser nulo.");
        CurrentBalance = new Money(initialBalance.Amount, initialBalance.Currency);
        IsActive = true;
    }

    public void UpdateName(string newName)
    {
        ValidateName(newName);
        Name = newName.Trim();
        SetUpdatedAt();
    }

    public void UpdateType(AccountType newType)
    {
        Type = newType;
        SetUpdatedAt();
    }

    public void Credit(Money amount)
    {
        if (amount.Amount <= 0)
            throw new DomainException("O valor de crédito deve ser estritamente positivo.");

        CurrentBalance = CurrentBalance + amount;
        SetUpdatedAt();
    }

    public void Debit(Money amount, bool allowNegative = false)
    {
        if (amount.Amount <= 0)
            throw new DomainException("O valor de débito deve ser estritamente positivo.");

        if (!allowNegative && Type != AccountType.CreditCard && (CurrentBalance - amount).Amount < 0)
        {
            throw new InsufficientBalanceException(CurrentBalance.Amount, amount.Amount);
        }

        CurrentBalance = CurrentBalance - amount;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome da conta não pode ser vazio.");

        if (name.Trim().Length < 3 || name.Trim().Length > 100)
            throw new DomainException("O nome da conta deve conter entre 3 e 100 caracteres.");
    }
}
