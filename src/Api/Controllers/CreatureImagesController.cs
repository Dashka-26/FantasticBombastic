using Api.Dtos.CreatureImages;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.CreatureImages.Commands;
using Domain.Creatures;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("creatures/{creatureId:guid}/images")]
[ApiController]
public sealed class CreatureImagesController(
    ISender sender,
    ICreatureImageQueries creatureImageQueries,
    ICreatureQueries creatureQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CreatureImageDto>>> GetCreatureImages(
        Guid creatureId,
        CancellationToken cancellationToken)
    {
        var id = new CreatureId(creatureId);
        var creature = await creatureQueries.GetByIdAsync(id, cancellationToken);

        return await creature.MatchAsync(
            Some: async _ =>
            {
                var images = await creatureImageQueries.GetByCreatureIdAsync(id, cancellationToken);
                ActionResult<IReadOnlyList<CreatureImageDto>> response =
                    images.Select(CreatureImageDto.FromDomainModel).ToList();
                return response;
            },
            None: () =>
            {
                ActionResult<IReadOnlyList<CreatureImageDto>> response = NotFound();
                return response;
            });
    }

    [HttpPost]
    public async Task<ActionResult<CreatureImageDto>> UploadCreatureImage(
        Guid creatureId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var command = new UploadCreatureImageCommand
        {
            CreatureId = creatureId,
            FileName = file.FileName,
            FileSize = file.Length,
            Content = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<CreatureImageDto>>(
            image => Created(
                $"/creatures/{creatureId}/images/{image.Id.Value}",
                CreatureImageDto.FromDomainModel(image)),
            error => error.ToObjectResult());
    }

    [HttpDelete("{imageId:guid}")]
    public async Task<IActionResult> DeleteCreatureImage(
        Guid creatureId,
        Guid imageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCreatureImageCommand
        {
            CreatureId = creatureId,
            ImageId = imageId
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }
}