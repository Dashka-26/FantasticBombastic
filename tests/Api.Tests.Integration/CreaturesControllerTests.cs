using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Creatures;
using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class CreaturesControllerTests : BaseIntegrationTest
{
    private readonly Realm _firstRealm;
    private readonly Realm _secondRealm;
    private readonly Category _firstCategory;
    private readonly Category _secondCategory;
    private readonly Category _thirdCategory;
    private readonly Creature _firstCreature;
    private readonly Creature _secondCreature;

    public CreaturesControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _firstRealm = CreaturesTestData.FirstTestRealm();
        _secondRealm = CreaturesTestData.SecondTestRealm();

        _firstCategory = CreaturesTestData.FirstTestCategory();
        _secondCategory = CreaturesTestData.SecondTestCategory();
        _thirdCategory = CreaturesTestData.ThirdTestCategory();

        _firstCreature = CreaturesTestData.FirstTestCreature(_firstRealm.Id);
        _secondCreature = CreaturesTestData.SecondTestCreature(_secondRealm.Id);
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await ClearDatabaseAsync();

        Context.Realms.AddRange(_firstRealm, _secondRealm);
        Context.Categories.AddRange(_firstCategory, _secondCategory, _thirdCategory);
        Context.Creatures.AddRange(_firstCreature, _secondCreature);

        Context.CreatureCategories.AddRange(
            CreatureCategory.New(_firstCreature.Id, _firstCategory.Id),
            CreatureCategory.New(_secondCreature.Id, _secondCategory.Id));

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
    public async Task ShouldGetAllCreaturesWithAssignedCategoriesAndRealm()
    {
        // Act
        var response = await Client.GetAsync("/creatures");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var creatures = await response.Content.ReadFromJsonAsync<List<CreatureDto>>();
        creatures.Should().NotBeNull();
        creatures!.Should().HaveCount(2);

        var ignis = creatures.Single(c => c.Id == _firstCreature.Id.Value);
        ignis.Title.Should().Be(_firstCreature.Title);
        ignis.Realm.Should().NotBeNull();
        ignis.Realm!.Id.Should().Be(_firstRealm.Id.Value);
        ignis.Categories.Should().ContainSingle(cat => cat.Id == _firstCategory.Id.Value);
    }

    [Fact]
    public async Task ShouldFilterCreaturesByQueryParameters()
    {
        // Act
        var response = await Client.GetAsync(
            $"/creatures?search=wyvern&categoryId={_firstCategory.Id.Value}&realmId={_firstRealm.Id.Value}&isMagical=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var creatures = await response.Content.ReadFromJsonAsync<List<CreatureDto>>();
        creatures.Should().NotBeNull();
        creatures!.Should().ContainSingle(c => c.Id == _firstCreature.Id.Value);
    }

    [Fact]
    public async Task ShouldGetCreatureById_WhenExists()
    {
        // Act
        var response = await Client.GetAsync($"/creatures/{_firstCreature.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<CreatureDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_firstCreature.Id.Value);
        dto.Title.Should().Be(_firstCreature.Title);
        dto.Attributes.DangerLevel.Should().Be(9);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingUnknownCreature()
    {
        // Act
        var response = await Client.GetAsync($"/creatures/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateCreature_AndPersistLinksAttributesAndSendNotification()
    {
        // Arrange
        var request = new CreateCreatureDto(
            Title: "Crystal Leviathan",
            Description: "Colossal serpent gliding beneath frozen abyssal trenches.",
            RealmId: _secondRealm.Id.Value,
            CategoryIds: [_firstCategory.Id.Value, _thirdCategory.Id.Value],
            Attributes: new CreatureAttributesDto(
                DangerLevel: 8,
                AverageLifespanYears: 900,
                WeightKg: 14500m,
                IsMagical: true,
                HabitatNotes: "Subglacial caverns"));

        // Act
        var response = await Client.PostAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreatureDto>();
        created.Should().NotBeNull();
        created!.Id.Should().NotBeEmpty();
        created.Categories.Should().HaveCount(2);

        Context.ChangeTracker.Clear();
        var dbCreature = await Context.Creatures
            .AsNoTracking()
            .Include(c => c.Categories)
            .FirstOrDefaultAsync(c => c.Id == new CreatureId(created.Id));

        dbCreature.Should().NotBeNull();
        dbCreature!.Title.Should().Be(request.Title);
        dbCreature.RealmId.Should().Be(_secondRealm.Id);
        dbCreature.Attributes.DangerLevel.Should().Be(8);
        dbCreature.Categories.Should().HaveCount(2);

        NotificationService.SentNotifications
            .Should().ContainSingle(c => c.Id == dbCreature.Id);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCreatingCreatureWithUnknownCategoryId()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var request = new CreateCreatureDto(
            Title: "Phantom Griffin",
            Description: "A spectral predator with silver feathers.",
            RealmId: _firstRealm.Id.Value,
            CategoryIds: [_firstCategory.Id.Value, missingCategoryId],
            Attributes: null);

        // Act
        var response = await Client.PostAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var message = await response.Content.ReadAsStringAsync();
        message.Should().Contain(missingCategoryId.ToString());
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCreatingCreatureWithUnknownRealmId()
    {
        // Arrange
        var request = new CreateCreatureDto(
            Title: "Void Walker",
            Description: "Entity drifting between collapsed star systems.",
            RealmId: Guid.NewGuid(),
            CategoryIds: [_firstCategory.Id.Value],
            Attributes: null);

        // Act
        var response = await Client.PostAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCreatingCreatureWithDuplicateTitle()
    {
        // Arrange
        var request = new CreateCreatureDto(
            Title: _firstCreature.Title,
            Description: "Another creature attempting to reuse an existing title.",
            RealmId: _firstRealm.Id.Value,
            CategoryIds: [_firstCategory.Id.Value],
            Attributes: null);

        // Act
        var response = await Client.PostAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenCreatingCreatureWithInvalidInput()
    {
        // Arrange
        var request = new CreateCreatureDto(
            Title: "Ab",
            Description: "",
            RealmId: Guid.Empty,
            CategoryIds: [],
            Attributes: new CreatureAttributesDto(99, -5, 0, true, null));

        // Act
        var response = await Client.PostAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateCreature_AndResyncCategoriesInTransaction()
    {
        // Arrange
        var request = new UpdateCreatureDto(
            Id: _firstCreature.Id.Value,
            Title: "Elder Ignis Wyvern",
            Description: "Updated description for the elder volcanic wyvern.",
            RealmId: _secondRealm.Id.Value,
            CategoryIds: [_secondCategory.Id.Value, _thirdCategory.Id.Value],
            Attributes: new CreatureAttributesDto(
                DangerLevel: 10,
                AverageLifespanYears: 600,
                WeightKg: 4100m,
                IsMagical: true,
                HabitatNotes: "Updated habitat"));

        // Act
        var response = await Client.PutAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<CreatureDto>();
        updated.Should().NotBeNull();
        updated!.Title.Should().Be(request.Title);
        updated.Categories.Select(c => c.Id)
            .Should().BeEquivalentTo([_secondCategory.Id.Value, _thirdCategory.Id.Value]);

        Context.ChangeTracker.Clear();
        var dbCreature = await Context.Creatures
            .AsNoTracking()
            .Include(c => c.Categories)
            .FirstAsync(c => c.Id == _firstCreature.Id);

        dbCreature.Title.Should().Be(request.Title);
        dbCreature.RealmId.Should().Be(_secondRealm.Id);
        dbCreature.UpdatedAt.Should().NotBeNull();
        dbCreature.Categories.Select(cc => cc.CategoryId)
            .Should().BeEquivalentTo([_secondCategory.Id, _thirdCategory.Id]);
    }

    [Fact]
    public async Task ShouldReturnNotFound_AndRollback_WhenUpdatingCreatureWithUnknownCategory()
    {
        // Arrange
        var request = new UpdateCreatureDto(
            Id: _firstCreature.Id.Value,
            Title: "Should Not Persist",
            Description: "Valid description that must be rolled back.",
            RealmId: _firstRealm.Id.Value,
            CategoryIds: [Guid.NewGuid()],
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        Context.ChangeTracker.Clear();
        var dbCreature = await Context.Creatures
            .AsNoTracking()
            .Include(c => c.Categories)
            .FirstAsync(c => c.Id == _firstCreature.Id);

        dbCreature.Title.Should().Be(_firstCreature.Title);
        dbCreature.Categories.Should().ContainSingle(cc => cc.CategoryId == _firstCategory.Id);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenUpdatingCreatureWithTitleTakenByAnother()
    {
        // Arrange
        var request = new UpdateCreatureDto(
            Id: _firstCreature.Id.Value,
            Title: _secondCreature.Title,
            Description: "Valid description with duplicate title.",
            RealmId: _firstRealm.Id.Value,
            CategoryIds: [_firstCategory.Id.Value],
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingUnknownCreature()
    {
        // Arrange
        var request = new UpdateCreatureDto(
            Id: Guid.NewGuid(),
            Title: "Ghost Creature",
            Description: "Valid description for non-existent creature.",
            RealmId: _firstRealm.Id.Value,
            CategoryIds: [_firstCategory.Id.Value],
            Attributes: null);

        // Act
        var response = await Client.PutAsJsonAsync("/creatures", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteCreature_AndCascadeLinksAndAttachments()
    {
        // Arrange
        var image = CreatureImagesTestData.FirstTestImage(_firstCreature.Id);
        Context.CreatureImages.Add(image);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"/creatures/{_firstCreature.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var creatureExists = await Context.Creatures
            .AnyAsync(c => c.Id == _firstCreature.Id);
        var linksExist = await Context.CreatureCategories
            .AnyAsync(cc => cc.CreatureId == _firstCreature.Id);
        var imagesExist = await Context.CreatureImages
            .AnyAsync(ci => ci.CreatureId == _firstCreature.Id);

        creatureExists.Should().BeFalse();
        linksExist.Should().BeFalse();
        imagesExist.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownCreature()
    {
        // Act
        var response = await Client.DeleteAsync($"/creatures/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}