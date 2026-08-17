using ControleFinancas.Domain.Common;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.ValueObjects;

namespace ControleFinancas.Domain.Entities;

public class Goal : Entity, IAggregateRoot
{
    public string Title { get; private set; }
    public Money TargetAmount { get; private set; }
    public Money CurrentAmount { get; private set; }
    public DateTime TargetDate { get; private set; }
    public bool IsCompleted { get; private set; }
    public string? Description { get; private set; }

    // Construtor protegido exigido pelo Entity Framework Core
    protected Goal() : base()
    {
        Title = string.Empty;
        TargetAmount = Money.Zero();
        CurrentAmount = Money.Zero();
    }

    public Goal(string title, Money targetAmount, DateTime targetDate, string? description = null) : base()
    {
        ValidateTitle(title);
        ValidateTargetAmount(targetAmount);
        ValidateTargetDate(targetDate);

        Title = title.Trim();
        TargetAmount = targetAmount;
        CurrentAmount = Money.Zero(targetAmount.Currency);
        TargetDate = DateTime.SpecifyKind(targetDate, DateTimeKind.Utc);
        Description = description?.Trim();
        IsCompleted = false;
    }

    /// <summary>
    /// Adiciona um valor economizado para esta meta.
    /// </summary>
    public void Deposit(Money amount)
    {
        if (amount.Amount <= 0)
            throw new DomainException("O valor depositado na meta deve ser estritamente maior que zero.");

        CurrentAmount = CurrentAmount + amount;

        // Se atingiu ou ultrapassou a meta, marca como concluída automaticamente
        if (CurrentAmount >= TargetAmount)
        {
            IsCompleted = true;
        }

        SetUpdatedAt();
    }

    /// <summary>
    /// Retira um valor da meta em caso de resgate.
    /// </summary>
    public void Withdraw(Money amount)
    {
        if (amount.Amount <= 0)
            throw new DomainException("O valor de resgate da meta deve ser maior que zero.");

        if (CurrentAmount < amount)
            throw new DomainException($"Saldo insuficiente na meta. Disponível: {CurrentAmount}, Tentativa: {amount}.");

        CurrentAmount = CurrentAmount - amount;

        if (CurrentAmount < TargetAmount)
        {
            IsCompleted = false;
        }

        SetUpdatedAt();
    }

    public void Update(string title, Money targetAmount, DateTime targetDate, string? description = null)
    {
        ValidateTitle(title);
        ValidateTargetAmount(targetAmount);
        ValidateTargetDate(targetDate);

        Title = title.Trim();
        TargetAmount = targetAmount;
        TargetDate = DateTime.SpecifyKind(targetDate, DateTimeKind.Utc);
        Description = description?.Trim();

        IsCompleted = CurrentAmount >= TargetAmount;
        SetUpdatedAt();
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("O título da meta é obrigatório.");

        if (title.Trim().Length < 3 || title.Trim().Length > 100)
            throw new DomainException("O título da meta deve ter entre 3 e 100 caracteres.");
    }

    private static void ValidateTargetAmount(Money amount)
    {
        if (amount == null || amount.Amount <= 0)
            throw new DomainException("O valor alvo da meta deve ser maior que zero.");
    }

    private static void ValidateTargetDate(DateTime targetDate)
    {
        if (targetDate <= DateTime.UtcNow.Date)
            throw new DomainException("A data limite da meta deve ser uma data futura.");
    }
}
