using Application.Realms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RealmErrorFactory
{
    public static ObjectResult ToObjectResult(
        this RealmException exception)
    {
        var problem = exception switch
        {
            RealmAlreadyExistsException error => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Realm already exists",
                Detail = error.Message
            },

            RealmNotFoundException error => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Realm not found",
                Detail = error.Message
            },

            RealmHasCreaturesException error => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Realm is in use",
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