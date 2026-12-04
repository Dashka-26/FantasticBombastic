using FluentValidation;

namespace Application.Creatures.Commands;

public sealed class UpdateCreatureCommandValidator : AbstractValidator<UpdateCreatureCommand>
{
    public UpdateCreatureCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.RealmId)
            .NotEmpty();

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();

        When(x => x.Attributes is not null, () =>
        {
            RuleFor(x => x.Attributes!.DangerLevel)
                .InclusiveBetween(1, 10)
                .When(x => x.Attributes!.DangerLevel.HasValue);

            RuleFor(x => x.Attributes!.AverageLifespanYears)
                .GreaterThan(0)
                .When(x => x.Attributes!.AverageLifespanYears.HasValue);

            RuleFor(x => x.Attributes!.WeightKg)
                .GreaterThan(0)
                .When(x => x.Attributes!.WeightKg.HasValue);
        });
    }
}