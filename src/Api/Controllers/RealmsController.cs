using Api.Dtos.Realms;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Realms.Commands;
using Domain.Realms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("realms")]
public sealed class RealmsController(
    ISender sender,
    IRealmQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var realms = await queries.GetAllAsync(cancellationToken);

        var response = realms
            .Select(RealmDto.FromDomainModel)
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["Id"] = ["Realm ID must not be empty."]
                })
            {
                Status = StatusCodes.Status400BadRequest
            });
        }

        var realm = await queries.GetByIdAsync(
            new RealmId(id),
            cancellationToken);

        return realm.Match<IActionResult>(
            Some: value => Ok(RealmDto.FromDomainModel(value)),
            None: () => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Realm not found",
                Detail = $"Realm '{id}' was not found."
            }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRealmDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateRealmCommand(
                request.Name,
                request.Description,
                request.Attributes?.ToDomainModel()),
            cancellationToken);

        return result.Match<IActionResult>(
            Right: realm => CreatedAtAction(
                nameof(GetById),
                new { id = realm.Id.Value },
                RealmDto.FromDomainModel(realm)),
            Left: error => error.ToObjectResult());
    }

    [HttpPut]
    public async Task<IActionResult> Update(
        [FromBody] UpdateRealmDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateRealmCommand(
                new RealmId(request.Id),
                request.Name,
                request.Description,
                request.Attributes?.ToDomainModel()),
            cancellationToken);

        return result.Match<IActionResult>(
            Right: realm => Ok(RealmDto.FromDomainModel(realm)),
            Left: error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeleteRealmCommand(new RealmId(id)),
            cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }
}