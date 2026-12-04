using FluentValidation;

namespace Application.LoreRecords.Commands;

public sealed class DeleteLoreRecordCommandValidator
    : AbstractValidator<DeleteLoreRecordCommand>
{
    public DeleteLoreRecordCommandValidator()
    {
        RuleFor(command => command.CreatureId)
            .NotEmpty()
            .WithMessage("Creature ID must not be empty.");

        RuleFor(command => command.RecordId)
            .NotEmpty()
            .WithMessage("Lore record ID must not be empty.");
    }
}