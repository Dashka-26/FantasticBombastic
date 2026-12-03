using Application.Categories.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class CategoryErrorFactory
{
    public static ObjectResult ToObjectResult(
        this CategoryException exception)
    {
        var problem = exception switch
        {
            CategoryAlreadyExistsException error => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Category already exists",
                Detail = error.Message
            },

            CategoryNotFoundException error => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Category not found",
                Detail = error.Message
            },

            CategoryHasCreaturesException error => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Category is in use",
                Detail = error.Message
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal server error",
                Detail = "An unexpected error occurred."
            }
        };

        return new ObjectResult(problem)
        {
            StatusCode = problem.Status
        };
    }
}