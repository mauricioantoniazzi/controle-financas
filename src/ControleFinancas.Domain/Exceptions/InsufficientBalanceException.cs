namespace ControleFinancas.Domain.Exceptions;

public class InsufficientBalanceException : DomainException
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedDebit { get; }

    public InsufficientBalanceException(decimal currentBalance, decimal attemptedDebit)
        : base($"Saldo insuficiente. Saldo atual: R$ {currentBalance:F2}, Tentativa de débito: R$ {attemptedDebit:F2}.")
    {
        CurrentBalance = currentBalance;
        AttemptedDebit = attemptedDebit;
    }
}
