using Api.Dtos.Creatures;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Creatures.Commands;
using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("creatures")]
[ApiController]
public sealed class CreaturesController(
    ISender sender,
    ICreatureQueries creatureQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CreatureDto>>> GetCreatures(
        [FromQuery] string? search,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? realmId,
        [FromQuery] bool? isMagical,
        CancellationToken cancellationToken)
    {
        var creatures = await creatureQueries.GetAllAsync(
            search,
            categoryId.HasValue ? new CategoryId(categoryId.Value) : null,
            realmId.HasValue ? new RealmId(realmId.Value) : null,
            isMagical,
            cancellationToken);

        return creatures.Select(CreatureDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CreatureDto>> GetCreature(
        Guid id,
        CancellationToken cancellationToken)
    {
        var creature = await creatureQueries.GetByIdAsync(
            new CreatureId(id),
            cancellationToken);

        return creature.Match<ActionResult<CreatureDto>>(
            c => CreatureDto.FromDomainModel(c),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<CreatureDto>> CreateCreature(
        [FromBody] CreateCreatureDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCreatureCommand
        {
            Title = request.Title,
            Description = request.Description,
            RealmId = request.RealmId,
            CategoryIds = request.CategoryIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<CreatureDto>>(
            c => CreatedAtAction(
                nameof(GetCreature),
                new { id = c.Id.Value },
                CreatureDto.FromDomainModel(c)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<CreatureDto>> UpdateCreature(
        [FromBody] UpdateCreatureDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCreatureCommand
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            RealmId = request.RealmId,
            CategoryIds = request.CategoryIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<CreatureDto>>(
            c => CreatureDto.FromDomainModel(c),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCreature(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCreatureCommand { Id = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}