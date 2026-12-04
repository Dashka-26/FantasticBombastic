using Domain.Categories;

namespace Api.Dtos.Categories;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static CategoryDto FromDomainModel(Category category)
    {
        return new CategoryDto(
            category.Id.Value,
            category.Name,
            category.CreatedAt,
            category.UpdatedAt);
    }
}