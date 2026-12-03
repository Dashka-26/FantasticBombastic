namespace Api.Dtos.Categories;

public sealed record UpdateCategoryDto(
    Guid Id,
    string Name);