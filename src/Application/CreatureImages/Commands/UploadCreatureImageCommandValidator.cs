using FluentValidation;

namespace Application.CreatureImages.Commands;

public sealed class UploadCreatureImageCommandValidator : AbstractValidator<UploadCreatureImageCommand>
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public UploadCreatureImageCommandValidator()
    {
        RuleFor(x => x.CreatureId)
            .NotEmpty();

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255)
            .Must(HasAllowedExtension)
            .WithMessage("Allowed file extensions are: .jpg, .jpeg, .png, .webp.");

        RuleFor(x => x.FileSize)
            .GreaterThan(0)
            .WithMessage("File must not be empty.")
            .LessThanOrEqualTo(MaxFileSizeBytes)
            .WithMessage("File size must not exceed 5 MB.");

        RuleFor(x => x.Content)
            .NotNull();
    }

    private static bool HasAllowedExtension(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        var extension = Path.GetExtension(fileName);
        return AllowedExtensions.Contains(extension);
    }
}