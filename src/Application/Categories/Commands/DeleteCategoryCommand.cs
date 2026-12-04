using Application.Categories.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.Categories.Commands;

public sealed record DeleteCategoryCommand
    : IRequest<Either<CategoryException, Unit>>
{
    public Guid Id { get; init; }
}

public sealed class DeleteCategoryCommandHandler(
    ICategoryRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<
        DeleteCategoryCommand,
        Either<CategoryException, Unit>>
{
    public async Task<Either<CategoryException, Unit>> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryId = new CategoryId(request.Id);

        try
        {
            var category = await repository.GetByIdAsync(
                categoryId,
                cancellationToken);

            return await category
                .Match<Task<Either<CategoryException, Unit>>>(
                    Some: existingCategory => DeleteAsync(
                        existingCategory,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<CategoryException, Unit>(
                            new CategoryNotFoundException(categoryId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CategoryException, Unit>(
                failureHandler.ForCategory(
                    exception,
                    categoryId));
        }
    }

    private async Task<Either<CategoryException, Unit>> DeleteAsync(
        Category category,
        CancellationToken cancellationToken)
    {
        var hasCreatures = await repository.HasCreaturesAsync(
            category.Id,
            cancellationToken);

        if (hasCreatures)
        {
            return Left<CategoryException, Unit>(
                new CategoryHasCreaturesException(category.Id));
        }

        repository.Remove(category);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<CategoryException, Unit>(Unit.Default);
    }
}