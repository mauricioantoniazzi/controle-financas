namespace ControleFinancas.Application.DTOs;

public record CategoryExpenseSummaryDto(
    Guid CategoryId,
    string CategoryName,
    string? CategoryColor,
    decimal TotalAmount,
    double Percentage
);

public record FinancialSummaryDto(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal NetBalance,
    IEnumerable<CategoryExpenseSummaryDto> ExpensesByCategory
);
