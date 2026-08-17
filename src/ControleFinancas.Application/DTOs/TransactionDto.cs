using ControleFinancas.Domain.Enums;

namespace ControleFinancas.Application.DTOs;

public record TransactionDto(
    Guid Id,
    string Description,
    decimal Amount,
    string Currency,
    TransactionType Type,
    TransactionStatus Status,
    DateTime Date,
    DateTime? DueDate,
    DateTime? PaymentDate,
    Guid AccountId,
    string? AccountName,
    Guid CategoryId,
    string? CategoryName,
    string? Notes,
    DateTime CreatedAt
);
