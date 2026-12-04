using Domain.Creatures;
using FluentValidation;

namespace Application.LoreRecords.Commands;

public sealed class CreateLoreRecordCommandValidator
    : AbstractValidator<CreateLoreRecordCommand>
{
    public CreateLoreRecordCommandValidator()
    {
        RuleFor(command => command.CreatureId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Creature ID is required.")
            .NotEqual(CreatureId.Empty())
            .WithMessage("Creature ID must not be empty.");

        RuleFor(command => command.AuthorName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Author name is required.")
            .MinimumLength(2)
            .WithMessage(
                "Author name must contain at least 2 characters.")
            .MaximumLength(100)
            .WithMessage(
                "Author name must not exceed 100 characters.");

        RuleFor(command => command.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MinimumLength(5)
            .WithMessage(
                "Content must contain at least 5 characters.")
            .MaximumLength(1000)
            .WithMessage(
                "Content must not exceed 1000 characters.");
    }
}