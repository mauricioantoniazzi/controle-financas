using ControleFinancas.Domain.Common;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Exceptions;

namespace ControleFinancas.Domain.Entities;

public class Category : Entity, IAggregateRoot
{
    public string Name { get; private set; }
    public TransactionType Type { get; private set; }
    public string? Color { get; private set; }
    public string? Icon { get; private set; }
    public bool IsActive { get; private set; }

    // EF Core constructor
    protected Category() : base()
    {
        Name = string.Empty;
    }

    public Category(string name, TransactionType type, string? color = null, string? icon = null) : base()
    {
        ValidateName(name);

        Name = name.Trim();
        Type = type;
        Color = color?.Trim();
        Icon = icon?.Trim();
        IsActive = true;
    }

    public void Update(string name, TransactionType type, string? color = null, string? icon = null)
    {
        ValidateName(name);

        Name = name.Trim();
        Type = type;
        Color = color?.Trim();
        Icon = icon?.Trim();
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
            throw new DomainException("O nome da categoria não pode ser vazio.");

        if (name.Trim().Length < 2 || name.Trim().Length > 50)
            throw new DomainException("O nome da categoria deve conter entre 2 e 50 caracteres.");
    }
}
