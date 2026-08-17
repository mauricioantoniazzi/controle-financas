namespace ControleFinancas.Application.DTOs;

public record GoalDto(
    Guid Id,
    string Title,
    decimal TargetAmount,
    decimal CurrentAmount,
    string Currency,
    DateTime TargetDate,
    bool IsCompleted,
    decimal ProgressPercentage,
    string? Description,
    DateTime CreatedAt
);
