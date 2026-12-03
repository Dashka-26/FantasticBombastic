using Domain.Categories;

namespace Application.Categories.Exceptions;

public abstract class CategoryException : Exception
{
    protected CategoryException(string message)
        : base(message)
    {
    }

    protected CategoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class CategoryAlreadyExistsException : CategoryException
{
    public CategoryAlreadyExistsException(string name)
        : base($"Category with name '{name}' already exists.")
    {
        Name = name;
    }

    public string Name { get; }
}

public sealed class CategoryNotFoundException : CategoryException
{
    public CategoryNotFoundException(CategoryId categoryId)
        : base($"Category '{categoryId}' was not found.")
    {
        CategoryId = categoryId;
    }

    public CategoryId CategoryId { get; }
}

public sealed class CategoryHasCreaturesException : CategoryException
{
    public CategoryHasCreaturesException(CategoryId categoryId)
        : base($"Category '{categoryId}' has associated creatures.")
    {
        CategoryId = categoryId;
    }

    public CategoryId CategoryId { get; }
}

public sealed class CategoryUnhandledException : CategoryException
{
    public CategoryUnhandledException(Exception innerException)
        : base(
            "An unexpected error occurred while processing the category.",
            innerException)
    {
    }
}