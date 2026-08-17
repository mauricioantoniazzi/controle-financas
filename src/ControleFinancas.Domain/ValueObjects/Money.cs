using ControleFinancas.Domain.Common;
using ControleFinancas.Domain.Exceptions;

namespace ControleFinancas.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    public static Money Zero(string currency = "BRL") => new(0m, currency);

    // EF Core parameterless constructor
    private Money()
    {
        Amount = 0m;
        Currency = "BRL";
    }

    public Money(decimal amount, string currency = "BRL")
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("A moeda (Currency) não pode ser vazia.");

        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
    }

    public Money Add(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public static Money operator +(Money left, Money right) => left.Add(right);
    public static Money operator -(Money left, Money right) => left.Subtract(right);

    public static bool operator >(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount > right.Amount;
    }

    public static bool operator <(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount < right.Amount;
    }

    public static bool operator >=(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount >= right.Amount;
    }

    public static bool operator <=(Money left, Money right)
    {
        left.ValidateSameCurrency(right);
        return left.Amount <= right.Amount;
    }

    private void ValidateSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"Não é possível realizar operações entre moedas distintas: '{Currency}' e '{other.Currency}'.");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Currency} {Amount:F2}";
}
