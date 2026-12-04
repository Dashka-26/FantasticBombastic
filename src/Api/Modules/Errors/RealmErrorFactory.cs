using Application.Realms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RealmErrorFactory
{
    public static ObjectResult ToObjectResult(
        this RealmException exception)
    {
        var statusCode = exception switch
        {
            RealmAlreadyExistsException =>
                StatusCodes.Status409Conflict,

            RealmNotFoundException =>
                StatusCodes.Status404NotFound,

            RealmHasCreaturesException =>
                StatusCodes.Status409Conflict,

            _ => StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(exception.Message)
        {
            StatusCode = statusCode
        };
    }
}