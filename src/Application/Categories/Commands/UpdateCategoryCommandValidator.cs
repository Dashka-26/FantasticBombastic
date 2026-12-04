using Domain.Categories;
using FluentValidation;

namespace Application.Categories.Commands;

public sealed class UpdateCategoryCommandValidator
    : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(command => command.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Category ID is required.")
            .NotEqual(CategoryId.Empty())
            .WithMessage("Category ID must not be empty.");

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MinimumLength(2)
            .WithMessage(
                "Category name must contain at least 2 characters.")
            .MaximumLength(255)
            .WithMessage(
                "Category name must not exceed 255 characters.");
    }
}