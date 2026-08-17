namespace ControleFinancas.Domain.Enums;

public enum TransactionStatus
{
    Pending = 1,   // Pendente / A pagar / A receber
    Completed = 2, // Concluída / Efetivada
    Cancelled = 3  // Cancelada
}
