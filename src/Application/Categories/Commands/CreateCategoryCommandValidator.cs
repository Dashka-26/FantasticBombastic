using FluentValidation;

namespace Application.Categories.Commands;

public sealed class CreateCategoryCommandValidator
    : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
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