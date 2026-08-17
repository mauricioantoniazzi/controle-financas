using ControleFinancas.Domain.Enums;

namespace ControleFinancas.Application.DTOs;

public record CategoryDto(
    Guid Id,
    string Name,
    TransactionType Type,
    string? Color,
    string? Icon,
    bool IsActive,
    DateTime CreatedAt
);
