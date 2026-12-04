using FluentValidation;

namespace Application.Realms.Commands;

public sealed class DeleteRealmCommandValidator
    : AbstractValidator<DeleteRealmCommand>
{
    public DeleteRealmCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("Realm ID must not be empty.");
    }
}