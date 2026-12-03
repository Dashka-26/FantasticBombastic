using Domain.Realms;
using FluentValidation;

namespace Application.Realms.Commands;

public sealed class UpdateRealmCommandValidator
    : AbstractValidator<UpdateRealmCommand>
{
    public UpdateRealmCommandValidator()
    {
        RuleFor(command => command.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Realm ID is required.")
            .NotEqual(RealmId.Empty())
            .WithMessage("Realm ID must not be empty.");

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Realm name is required.")
            .MinimumLength(3)
            .WithMessage(
                "Realm name must contain at least 3 characters.")
            .MaximumLength(255)
            .WithMessage(
                "Realm name must not exceed 255 characters.");

        RuleFor(command => command.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Realm description is required.")
            .MinimumLength(3)
            .WithMessage(
                "Realm description must contain at least 3 characters.")
            .MaximumLength(500)
            .WithMessage(
                "Realm description must not exceed 500 characters.");

        When(command => command.Attributes is not null, () =>
        {
            RuleFor(command => command.Attributes!.MagicDensity)
                .InclusiveBetween(0, 100)
                .WithMessage(
                    "Magic density must be between 0 and 100.");

            RuleFor(command => command.Attributes!.Climate)
                .MaximumLength(255)
                .WithMessage(
                    "Climate must not exceed 255 characters.");
        });
    }
}