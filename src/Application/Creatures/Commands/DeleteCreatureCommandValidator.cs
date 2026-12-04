using FluentValidation;

namespace Application.Creatures.Commands;

public sealed class DeleteCreatureCommandValidator : AbstractValidator<DeleteCreatureCommand>
{
    public DeleteCreatureCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}