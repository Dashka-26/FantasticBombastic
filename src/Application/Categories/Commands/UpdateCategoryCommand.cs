using Application.Categories.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Categories.Commands;

public sealed record UpdateCategoryCommand(CategoryId Id, string Name)
    : IRequest<Either<CategoryException, Category>>;

public sealed class UpdateCategoryCommandHandler(
    ICategoryRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<
        UpdateCategoryCommand,
        Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var category = await repository.GetByIdAsync(
                request.Id,
                cancellationToken);

            return await category
                .Match<Task<Either<CategoryException, Category>>>(
                    Some: existingCategory => UpdateAsync(
                        existingCategory,
                        request.Name,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<CategoryException, Category>(
                            new CategoryNotFoundException(request.Id))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CategoryException, Category>(
                failureHandler.ForCategory(
                    exception,
                    request.Id,
                    request.Name));
        }
    }

    private async Task<Either<CategoryException, Category>> UpdateAsync(
        Category category,
        string name,
        CancellationToken cancellationToken)
    {
        var categoryWithName = await repository.GetByNameAsync(
            name,
            cancellationToken);

        return await categoryWithName
            .Match<Task<Either<CategoryException, Category>>>(
                Some: existingCategory =>
                    existingCategory.Id == category.Id
                        ? SaveAsync(category, name, cancellationToken)
                        : Task.FromResult(
                            Left<CategoryException, Category>(
                                new CategoryAlreadyExistsException(name))),
                None: () => SaveAsync(
                    category,
                    name,
                    cancellationToken));
    }

    private async Task<Either<CategoryException, Category>> SaveAsync(
        Category category,
        string name,
        CancellationToken cancellationToken)
    {
        category.UpdateDetails(name);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<CategoryException, Category>(category);
    }
}