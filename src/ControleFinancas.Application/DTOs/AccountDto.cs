using ControleFinancas.Domain.Enums;

namespace ControleFinancas.Application.DTOs;

public record AccountDto(
    Guid Id,
    string Name,
    AccountType Type,
    decimal InitialBalance,
    decimal CurrentBalance,
    string Currency,
    bool IsActive,
    DateTime CreatedAt
);
