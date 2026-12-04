using Domain.Categories;
using FluentValidation;

namespace Application.Categories.Commands;

public sealed class DeleteCategoryCommandValidator
    : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(command => command.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Category ID is required.")
            .NotEqual(CategoryId.Empty())
            .WithMessage("Category ID must not be empty.");
    }
}