using FluentValidation;

namespace Application.CreatureImages.Commands;

public sealed class DeleteCreatureImageCommandValidator : AbstractValidator<DeleteCreatureImageCommand>
{
    public DeleteCreatureImageCommandValidator()
    {
        RuleFor(x => x.CreatureId)
            .NotEmpty();

        RuleFor(x => x.ImageId)
            .NotEmpty();
    }
}