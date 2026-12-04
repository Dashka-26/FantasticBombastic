using Application.CreatureImages.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class CreatureImageErrorFactory
{
    public static ObjectResult ToObjectResult(this CreatureImageException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                CreatureImageNotFoundException
                    or CreatureImageCreatureNotFoundException => StatusCodes.Status404NotFound,
                CreatureImageUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("CreatureImage error handler is not implemented.")
            }
        };
    }
}