using Api.Dtos.LoreRecords;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.LoreRecords.Commands;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using LanguageExt;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("creatures/{creatureId:guid}/records")]
public sealed class LoreRecordsController(
    ISender sender,
    ILoreRecordQueries queries,
    ICreatureQueries creatureQueries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        Guid creatureId,
        CancellationToken cancellationToken)
    {
        var id = new CreatureId(creatureId);

        var creature = await creatureQueries.GetByIdAsync(
            id,
            cancellationToken);

        return await creature.MatchAsync<Creature, IActionResult>(
            Some: async _ =>
            {
                var records = await queries.GetByCreatureIdAsync(
                    id,
                    cancellationToken);

                var response = records
                    .Select(LoreRecordDto.FromDomainModel)
                    .ToArray();

                return Ok(response);
            },
            None: () => new LoreRecordCreatureNotFoundException(id)
                .ToObjectResult());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid creatureId,
        [FromBody] CreateLoreRecordDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateLoreRecordCommand
            {
                CreatureId = creatureId,
                AuthorName = request.AuthorName,
                Content = request.Content
            },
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
            new DeleteLoreRecordCommand
            {
                CreatureId = creatureId,
                RecordId = recordId
            },
            cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }
}