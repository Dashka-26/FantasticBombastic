using Domain.Categories;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Option<Category>> GetByIdAsync(
        CategoryId id,
        CancellationToken cancellationToken);

    Task<Option<Category>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken);

    Task<bool> HasCreaturesAsync(
        CategoryId id,
        CancellationToken cancellationToken);

    void Add(Category category);

    void Remove(Category category);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
