using Application.Creatures.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class CreatureErrorFactory
{
    public static ObjectResult ToObjectResult(this CreatureException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                CreatureAlreadyExistsException => StatusCodes.Status409Conflict,
                CreatureNotFoundException
                    or CreatureRealmNotFoundException
                    or CreatureCategoriesNotFoundException => StatusCodes.Status404NotFound,
                CreatureUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Creature error handler is not implemented.")
            }
        };
    }
}