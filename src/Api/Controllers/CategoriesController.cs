using Api.Dtos.Categories;
using Api.Modules.Errors;
using Application.Categories.Commands;
using Application.Categories.Exceptions;
using Application.Common.Interfaces.Queries;
using Domain.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("categories")]
public sealed class CategoriesController(
    ISender sender,
    ICategoryQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await queries.GetAllAsync(cancellationToken);

        var response = categories
            .Select(CategoryDto.FromDomainModel)
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var categoryId = new CategoryId(id);

        var category = await queries.GetByIdAsync(
            categoryId,
            cancellationToken);

        return category.Match<IActionResult>(
            Some: value => Ok(CategoryDto.FromDomainModel(value)),
            None: () => new CategoryNotFoundException(categoryId)
                .ToObjectResult());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateCategoryCommand
            {
                Name = request.Name
            },
            cancellationToken);

        return result.Match<IActionResult>(
            Right: category => CreatedAtAction(
                nameof(GetById),
                new { id = category.Id.Value },
                CategoryDto.FromDomainModel(category)),
            Left: error => error.ToObjectResult());
    }

    [HttpPut]
    public async Task<IActionResult> Update(
        [FromBody] UpdateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateCategoryCommand
            {
                Id = request.Id,
                Name = request.Name
            },
            cancellationToken);

        return result.Match<IActionResult>(
            Right: category => Ok(CategoryDto.FromDomainModel(category)),
            Left: error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeleteCategoryCommand
            {
                Id = id
            },
            cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }
}