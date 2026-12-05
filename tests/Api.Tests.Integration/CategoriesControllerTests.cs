using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Categories;
using Domain.Categories;
using Domain.Creatures;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class CategoriesControllerTests : BaseIntegrationTest
{
    private readonly Category _firstCategory =
        CategoriesTestData.FirstTestCategory();

    private readonly Category _secondCategory =
        CategoriesTestData.SecondTestCategory();

    public CategoriesControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await ClearDatabaseAsync();

        Context.Categories.AddRange(_firstCategory, _secondCategory);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public override async Task DisposeAsync()
    {
        try
        {
            await ClearDatabaseAsync();
        }
        finally
        {
            await base.DisposeAsync();
        }
    }

    [Fact]
    public async Task ShouldGetAllCategories()
    {
        var response = await Client.GetAsync("/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var categories =
            await response.Content.ReadFromJsonAsync<List<CategoryDto>>();

        categories.Should().NotBeNull();
        categories!.Should().HaveCount(2);
        categories.Should().ContainSingle(
            category => category.Id == _firstCategory.Id.Value
                        && category.Name == _firstCategory.Name);
        categories.Should().ContainSingle(
            category => category.Id == _secondCategory.Id.Value
                        && category.Name == _secondCategory.Name);

        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldGetCategoryById()
    {
        var response = await Client.GetAsync(
            $"/categories/{_firstCategory.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var category =
            await response.Content.ReadFromJsonAsync<CategoryDto>();

        category.Should().NotBeNull();
        category!.Id.Should().Be(_firstCategory.Id.Value);
        category.Name.Should().Be(_firstCategory.Name);

        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(value => value.Id == _firstCategory.Id);

        category.CreatedAt.Should().Be(stored.CreatedAt);
        category.UpdatedAt.Should().Be(stored.UpdatedAt);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingUnknownCategory()
    {
        var id = CategoryId.New();

        var response = await Client.GetAsync($"/categories/{id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var message = await response.Content.ReadAsStringAsync();
        message.Should().Contain(id.ToString());

        (await Context.Categories.AnyAsync(category => category.Id == id))
            .Should().BeFalse();
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldCreateCategory_AndPersistIt()
    {
        var request = new CreateCategoryDto("Aquatic Creatures");

        var response = await Client.PostAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var category =
            await response.Content.ReadFromJsonAsync<CategoryDto>();

        category.Should().NotBeNull();
        category!.Id.Should().NotBeEmpty();
        category.Name.Should().Be(request.Name);
        category.UpdatedAt.Should().BeNull();

        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString()
            .Should().EndWith($"/categories/{category.Id}");

        var id = new CategoryId(category.Id);
        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(value => value.Id == id);

        stored.Name.Should().Be(request.Name);
        stored.CreatedAt.Should().BeCloseTo(
            category.CreatedAt,
            TimeSpan.FromTicks(10));
        (await Context.Categories.CountAsync()).Should().Be(3);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCreatingDuplicateName()
    {
        var request = new CreateCategoryDto(_firstCategory.Name);

        var response = await Client.PostAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var message = await response.Content.ReadAsStringAsync();
        message.Should().Contain(_firstCategory.Name);

        (await Context.Categories.CountAsync()).Should().Be(2);
        (await Context.Categories.CountAsync(
            category => category.Name == _firstCategory.Name))
            .Should().Be(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(256)]
    public async Task ShouldRejectInvalidName_WhenCreating(int length)
    {
        var request = new CreateCategoryDto(new string('a', length));

        var response = await Client.PostAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");

        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldUpdateCategory_AndPersistChanges()
    {
        var before = await Context.Categories.AsNoTracking()
            .SingleAsync(category => category.Id == _firstCategory.Id);

        var request = new UpdateCategoryDto(
            _firstCategory.Id.Value,
            "Updated Dragons");

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var category =
            await response.Content.ReadFromJsonAsync<CategoryDto>();

        category.Should().NotBeNull();
        category!.Id.Should().Be(request.Id);
        category.Name.Should().Be(request.Name);
        category.UpdatedAt.Should().NotBeNull();

        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(value => value.Id == _firstCategory.Id);

        stored.Name.Should().Be(request.Name);
        stored.CreatedAt.Should().Be(before.CreatedAt);
        stored.UpdatedAt.Should().NotBeNull();
        stored.UpdatedAt!.Value.Should().BeCloseTo(
            category.UpdatedAt!.Value,
            TimeSpan.FromTicks(10));
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldAllowUpdatingCategoryToItsOwnName()
    {
        var request = new UpdateCategoryDto(
            _firstCategory.Id.Value,
            _firstCategory.Name);

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(category => category.Id == _firstCategory.Id);

        stored.Name.Should().Be(_firstCategory.Name);
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenUpdatingToAnotherCategoryName()
    {
        var before = await Context.Categories.AsNoTracking()
            .SingleAsync(category => category.Id == _firstCategory.Id);

        var request = new UpdateCategoryDto(
            _firstCategory.Id.Value,
            _secondCategory.Name);

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(category => category.Id == _firstCategory.Id);

        stored.Name.Should().Be(before.Name);
        stored.UpdatedAt.Should().Be(before.UpdatedAt);
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(256)]
    public async Task ShouldRejectInvalidName_WhenUpdating(int length)
    {
        var request = new UpdateCategoryDto(
            _firstCategory.Id.Value,
            new string('a', length));

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");

        var stored = await Context.Categories.AsNoTracking()
            .SingleAsync(category => category.Id == _firstCategory.Id);

        stored.Name.Should().Be(_firstCategory.Name);
        stored.UpdatedAt.Should().BeNull();
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingUnknownCategory()
    {
        var id = CategoryId.New();
        var request = new UpdateCategoryDto(id.Value, "Unknown Category");

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Categories.AnyAsync(category => category.Id == id))
            .Should().BeFalse();
        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyId_WhenUpdating()
    {
        var request = new UpdateCategoryDto(Guid.Empty, "Valid Name");

        var response = await Client.PutAsJsonAsync("/categories", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Id");

        (await Context.Categories.CountAsync()).Should().Be(2);
        (await Context.Categories.AnyAsync(
            category => category.Name == request.Name))
            .Should().BeFalse();
    }

    [Fact]
    public async Task ShouldDeleteCategoryWithoutCreatures()
    {
        var response = await Client.DeleteAsync(
            $"/categories/{_firstCategory.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Categories.AnyAsync(
            category => category.Id == _firstCategory.Id))
            .Should().BeFalse();

        (await Context.Categories.AnyAsync(
            category => category.Id == _secondCategory.Id))
            .Should().BeTrue();

        (await Context.Categories.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownCategory()
    {
        var response = await Client.DeleteAsync(
            $"/categories/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyId_WhenDeleting()
    {
        var response = await Client.DeleteAsync(
            $"/categories/{Guid.Empty}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Id");

        (await Context.Categories.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenDeletingCategoryWithCreature()
    {
        var realm = CreaturesTestData.FirstTestRealm();
        var creature = CreaturesTestData.FirstTestCreature(realm.Id);

        Context.Realms.Add(realm);
        Context.Creatures.Add(creature);
        Context.CreatureCategories.Add(
            CreatureCategory.New(creature.Id, _firstCategory.Id));

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var response = await Client.DeleteAsync(
            $"/categories/{_firstCategory.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await Context.Categories.AnyAsync(
            category => category.Id == _firstCategory.Id))
            .Should().BeTrue();

        (await Context.Creatures.AnyAsync(
            value => value.Id == creature.Id))
            .Should().BeTrue();

        (await Context.CreatureCategories.AnyAsync(
            link => link.CreatureId == creature.Id
                    && link.CategoryId == _firstCategory.Id))
            .Should().BeTrue();

        (await Context.Categories.CountAsync()).Should().Be(2);
    }
}