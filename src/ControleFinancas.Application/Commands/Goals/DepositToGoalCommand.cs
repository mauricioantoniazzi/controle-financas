using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Exceptions;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace ControleFinancas.Application.Commands.Goals;

public record DepositToGoalCommand(
    Guid GoalId,
    decimal Amount,
    string Currency = "BRL"
) : IRequest<GoalDto>;

public class DepositToGoalCommandValidator : AbstractValidator<DepositToGoalCommand>
{
    public DepositToGoalCommandValidator()
    {
        RuleFor(x => x.GoalId)
            .NotEmpty().WithMessage("O identificador da meta é obrigatório.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("O valor do depósito deve ser maior que zero.");
    }
}

public class DepositToGoalCommandHandler : IRequestHandler<DepositToGoalCommand, GoalDto>
{
    private readonly IGoalRepository _goalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DepositToGoalCommandHandler(IGoalRepository goalRepository, IUnitOfWork unitOfWork)
    {
        _goalRepository = goalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<GoalDto> Handle(DepositToGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await _goalRepository.GetByIdAsync(request.GoalId, cancellationToken)
            ?? throw new EntityNotFoundException("Meta", request.GoalId);

        var depositMoney = new Money(request.Amount, request.Currency);

        // Executa o método rico do Domínio (que calcula se a meta foi batida)
        goal.Deposit(depositMoney);

        _goalRepository.Update(goal);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        decimal progress = goal.TargetAmount.Amount > 0
            ? Math.Round((goal.CurrentAmount.Amount / goal.TargetAmount.Amount) * 100, 2)
            : 0;

        return new GoalDto(
            goal.Id,
            goal.Title,
            goal.TargetAmount.Amount,
            goal.CurrentAmount.Amount,
            goal.TargetAmount.Currency,
            goal.TargetDate,
            goal.IsCompleted,
            progress,
            goal.Description,
            goal.CreatedAt
        );
    }
}
