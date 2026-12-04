using Application.Categories.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Categories.Commands;

public sealed record CreateCategoryCommand(string Name)
    : IRequest<Either<CategoryException, Category>>;

public sealed class CreateCategoryCommandHandler(
    ICategoryRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<
        CreateCategoryCommand,
        Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var existingCategory = await repository.GetByNameAsync(
                request.Name,
                cancellationToken);

            return await existingCategory
                .Match<Task<Either<CategoryException, Category>>>(
                    Some: _ => Task.FromResult(
                        Left<CategoryException, Category>(
                            new CategoryAlreadyExistsException(
                                request.Name))),
                    None: async () =>
                    {
                        var category = Category.New(
                            CategoryId.New(),
                            request.Name);

                        repository.Add(category);

                        await repository.SaveChangesAsync(
                            cancellationToken);

                        return Right<CategoryException, Category>(
                            category);
                    });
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
                    CategoryId.Empty(),
                    request.Name));
        }
    }
}