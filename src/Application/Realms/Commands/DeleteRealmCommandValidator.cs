using Domain.Realms;
using FluentValidation;

namespace Application.Realms.Commands;

public sealed class DeleteRealmCommandValidator
    : AbstractValidator<DeleteRealmCommand>
{
    public DeleteRealmCommandValidator()
    {
        RuleFor(command => command.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Realm ID is required.")
            .NotEqual(RealmId.Empty())
            .WithMessage("Realm ID must not be empty.");
    }
}