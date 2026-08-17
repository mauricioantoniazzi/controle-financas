using ControleFinancas.Application.DTOs;
using ControleFinancas.Domain.Entities;
using ControleFinancas.Domain.Enums;
using ControleFinancas.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace ControleFinancas.Application.Commands.Categories;

public record CreateCategoryCommand(
    string Name,
    TransactionType Type,
    string? Color = null,
    string? Icon = null
) : IRequest<CategoryDto>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome da categoria é obrigatório.")
            .Length(2, 50).WithMessage("O nome da categoria deve ter entre 2 e 50 caracteres.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tipo de transação da categoria inválido.");

        RuleFor(x => x.Color)
            .MaximumLength(30).WithMessage("O código de cor deve ter no máximo 30 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Color));

        RuleFor(x => x.Icon)
            .MaximumLength(50).WithMessage("O ícone deve ter no máximo 50 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Icon));
    }
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category(request.Name, request.Type, request.Color, request.Icon);

        await _categoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryDto(
            category.Id,
            category.Name,
            category.Type,
            category.Color,
            category.Icon,
            category.IsActive,
            category.CreatedAt
        );
    }
}
