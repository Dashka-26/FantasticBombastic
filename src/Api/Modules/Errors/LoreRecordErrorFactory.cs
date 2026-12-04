using Application.LoreRecords.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class LoreRecordErrorFactory
{
    public static ObjectResult ToObjectResult(
        this LoreRecordException exception)
    {
        var problem = exception switch
        {
            LoreRecordNotFoundException error => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Lore record not found",
                Detail = error.Message
            },

            LoreRecordCreatureNotFoundException error =>
                new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Creature not found",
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