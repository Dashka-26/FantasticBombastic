using Application.LoreRecords.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class LoreRecordErrorFactory
{
    public static ObjectResult ToObjectResult(
        this LoreRecordException exception)
    {
        var statusCode = exception switch
        {
            LoreRecordNotFoundException =>
                StatusCodes.Status404NotFound,

            LoreRecordCreatureNotFoundException =>
                StatusCodes.Status404NotFound,

            _ => StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(exception.Message)
        {
            StatusCode = statusCode
        };
    }
}