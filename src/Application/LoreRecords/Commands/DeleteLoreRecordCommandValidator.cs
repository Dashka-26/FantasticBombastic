using Domain.Creatures;
using Domain.LoreRecords;
using FluentValidation;

namespace Application.LoreRecords.Commands;

public sealed class DeleteLoreRecordCommandValidator
    : AbstractValidator<DeleteLoreRecordCommand>
{
    public DeleteLoreRecordCommandValidator()
    {
        RuleFor(command => command.CreatureId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Creature ID is required.")
            .NotEqual(CreatureId.Empty())
            .WithMessage("Creature ID must not be empty.");

        RuleFor(command => command.RecordId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Lore record ID is required.")
            .NotEqual(LoreRecordId.Empty())
            .WithMessage("Lore record ID must not be empty.");
    }
}