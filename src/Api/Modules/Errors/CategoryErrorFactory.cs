using Application.Categories.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class CategoryErrorFactory
{
    public static ObjectResult ToObjectResult(
        this CategoryException exception)
    {
        var statusCode = exception switch
        {
            CategoryAlreadyExistsException =>
                StatusCodes.Status409Conflict,

            CategoryNotFoundException =>
                StatusCodes.Status404NotFound,

            CategoryHasCreaturesException =>
                StatusCodes.Status409Conflict,

            _ => StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(exception.Message)
        {
            StatusCode = statusCode
        };
    }
}