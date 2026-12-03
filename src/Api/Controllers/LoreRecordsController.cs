using Api.Dtos.LoreRecords;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.LoreRecords.Commands;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using Domain.LoreRecords;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("creatures/{creatureId:guid}/records")]
public sealed class LoreRecordsController(
    ISender sender,
    ILoreRecordQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        Guid creatureId,
        CancellationToken cancellationToken)
    {
        if (creatureId == Guid.Empty)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["CreatureId"] = ["Creature ID must not be empty."]
                })
            {
                Status = StatusCodes.Status400BadRequest
            });
        }

        var records = await queries.GetByCreatureIdAsync(
            new CreatureId(creatureId),
            cancellationToken);

        return records.Match<IActionResult>(
            Some: values => Ok(
                values
                    .Select(LoreRecordDto.FromDomainModel)
                    .ToArray()),
            None: () => new LoreRecordCreatureNotFoundException(
                    new CreatureId(creatureId))
                .ToObjectResult());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid creatureId,
        [FromBody] CreateLoreRecordDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateLoreRecordCommand(
                new CreatureId(creatureId),
                request.AuthorName,
                request.Content),
            cancellationToken);

        return result.Match<IActionResult>(
            Right: record => StatusCode(
                StatusCodes.Status201Created,
                LoreRecordDto.FromDomainModel(record)),
            Left: error => error.ToObjectResult());
    }

    [HttpDelete("{recordId:guid}")]
    public async Task<IActionResult> Delete(
        Guid creatureId,
        Guid recordId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeleteLoreRecordCommand(
                new CreatureId(creatureId),
                new LoreRecordId(recordId)),
            cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }
}