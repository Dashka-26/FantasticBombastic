using Application.Categories.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.Categories.Commands;

public sealed record DeleteCategoryCommand(CategoryId Id)
    : IRequest<Either<CategoryException, Unit>>;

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
        try
        {
            var category = await repository.GetByIdAsync(
                request.Id,
                cancellationToken);

            return await category
                .Match<Task<Either<CategoryException, Unit>>>(
                    Some: existingCategory => DeleteAsync(
                        existingCategory,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<CategoryException, Unit>(
                            new CategoryNotFoundException(request.Id))));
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
                    request.Id));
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