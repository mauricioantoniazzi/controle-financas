using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Repositories;
using ControleFinancas.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace ControleFinancas.Application.Commands.Goals;

public record CreateGoalCommand(
    string Title,
    decimal TargetAmount,
    DateTime TargetDate,
    string? Description = null,
    string Currency = "BRL"
) : IRequest<GoalDto>;

public class CreateGoalCommandValidator : AbstractValidator<CreateGoalCommand>
{
    public CreateGoalCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título da meta é obrigatório.")
            .Length(3, 100).WithMessage("O título deve ter entre 3 e 100 caracteres.");

        RuleFor(x => x.TargetAmount)
            .GreaterThan(0).WithMessage("O valor alvo deve ser maior que zero.");

        RuleFor(x => x.TargetDate)
            .GreaterThan(DateTime.UtcNow.Date).WithMessage("A data limite deve ser uma data futura.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("A moeda deve ter 3 caracteres (ex: BRL).");
    }
}

public class CreateGoalCommandHandler : IRequestHandler<CreateGoalCommand, GoalDto>
{
    private readonly IGoalRepository _goalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateGoalCommandHandler(IGoalRepository goalRepository, IUnitOfWork unitOfWork)
    {
        _goalRepository = goalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<GoalDto> Handle(CreateGoalCommand request, CancellationToken cancellationToken)
    {
        var targetMoney = new Money(request.TargetAmount, request.Currency);
        var goal = new Goal(request.Title, targetMoney, request.TargetDate, request.Description);

        await _goalRepository.AddAsync(goal, cancellationToken);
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
