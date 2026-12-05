using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Realms;
using Domain.Realms;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class RealmsControllerTests : BaseIntegrationTest
{
    private readonly Realm _firstRealm =
        RealmsTestData.FirstTestRealm();

    private readonly Realm _secondRealm =
        RealmsTestData.SecondTestRealm();

    public RealmsControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await ClearDatabaseAsync();

        Context.Realms.AddRange(_firstRealm, _secondRealm);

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
    public async Task ShouldGetAllRealms()
    {
        var response = await Client.GetAsync("/realms");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var realms =
            await response.Content.ReadFromJsonAsync<List<RealmDto>>();

        realms.Should().NotBeNull();
        realms!.Should().HaveCount(2);
        realms.Should().ContainSingle(
            realm => realm.Id == _firstRealm.Id.Value
                     && realm.Name == _firstRealm.Name);
        realms.Should().ContainSingle(
            realm => realm.Id == _secondRealm.Id.Value
                     && realm.Name == _secondRealm.Name);

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldGetRealmWithAttributes()
    {
        var response = await Client.GetAsync(
            $"/realms/{_firstRealm.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var realm = await response.Content.ReadFromJsonAsync<RealmDto>();

        realm.Should().NotBeNull();
        realm!.Id.Should().Be(_firstRealm.Id.Value);
        realm.Name.Should().Be(_firstRealm.Name);
        realm.Description.Should().Be(_firstRealm.Description);

        realm.Attributes.Should().NotBeNull();
        realm.Attributes.Climate.Should().Be(
            _firstRealm.Attributes.Climate);
        realm.Attributes.MagicDensity.Should().Be(
            _firstRealm.Attributes.MagicDensity);
        realm.Attributes.IsAccessibleToHumans.Should().Be(
            _firstRealm.Attributes.IsAccessibleToHumans);

        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(value => value.Id == _firstRealm.Id);

        realm.CreatedAt.Should().Be(stored.CreatedAt);
        realm.Attributes.Should().BeEquivalentTo(
            RealmAttributesDto.FromDomainModel(stored.Attributes));
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingUnknownRealm()
    {
        var id = RealmId.New();

        var response = await Client.GetAsync($"/realms/{id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Realms.AnyAsync(realm => realm.Id == id))
            .Should().BeFalse();
        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldCreateRealm_AndPersistAttributes()
    {
        var request = new CreateRealmDto(
            "Crystal Realm",
            "A realm covered with crystalline mountains.",
            new RealmAttributesDto("Cold", 90, false));

        var response = await Client.PostAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var realm = await response.Content.ReadFromJsonAsync<RealmDto>();

        realm.Should().NotBeNull();
        realm!.Id.Should().NotBeEmpty();
        realm.Name.Should().Be(request.Name);
        realm.Description.Should().Be(request.Description);
        realm.Attributes.Should().BeEquivalentTo(request.Attributes);
        realm.UpdatedAt.Should().BeNull();

        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString()
            .Should().EndWith($"/realms/{realm.Id}");

        var id = new RealmId(realm.Id);
        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(value => value.Id == id);

        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Attributes.Climate.Should().Be("Cold");
        stored.Attributes.MagicDensity.Should().Be(90);
        stored.Attributes.IsAccessibleToHumans.Should().BeFalse();
        stored.CreatedAt.Should().BeCloseTo(
            realm.CreatedAt,
            TimeSpan.FromTicks(10));

        (await Context.Realms.CountAsync()).Should().Be(3);
    }

    [Fact]
    public async Task ShouldCreateRealmWithoutAttributes()
    {
        var request = new CreateRealmDto(
            "Plain Realm",
            "A realm with unspecified attributes.");

        var response = await Client.PostAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var realm = await response.Content.ReadFromJsonAsync<RealmDto>();

        realm.Should().NotBeNull();
        realm!.Attributes.Should().NotBeNull();
        realm.Attributes.Climate.Should().BeNull();
        realm.Attributes.MagicDensity.Should().BeNull();
        realm.Attributes.IsAccessibleToHumans.Should().BeNull();

        var id = new RealmId(realm.Id);
        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(value => value.Id == id);

        stored.Attributes.Climate.Should().BeNull();
        stored.Attributes.MagicDensity.Should().BeNull();
        stored.Attributes.IsAccessibleToHumans.Should().BeNull();
        (await Context.Realms.CountAsync()).Should().Be(3);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCreatingDuplicateName()
    {
        var request = new CreateRealmDto(
            _firstRealm.Name,
            "Another valid description.");

        var response = await Client.PostAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await Context.Realms.CountAsync()).Should().Be(2);
        (await Context.Realms.CountAsync(
            realm => realm.Name == _firstRealm.Name))
            .Should().Be(1);
    }

    public static IEnumerable<object[]> InvalidRequests()
    {
        yield return
        [
            new CreateRealmDto("", "Valid description"),
            "Name"
        ];

        yield return
        [
            new CreateRealmDto("AB", "Valid description"),
            "Name"
        ];

        yield return
        [
            new CreateRealmDto(new string('a', 256), "Valid description"),
            "Name"
        ];

        yield return
        [
            new CreateRealmDto("Valid Realm", ""),
            "Description"
        ];

        yield return
        [
            new CreateRealmDto("Valid Realm", "AB"),
            "Description"
        ];

        yield return
        [
            new CreateRealmDto("Valid Realm", new string('a', 501)),
            "Description"
        ];

        yield return
        [
            new CreateRealmDto(
                "Valid Realm",
                "Valid description",
                new RealmAttributesDto("Cold", -1, true)),
            "Attributes.MagicDensity"
        ];

        yield return
        [
            new CreateRealmDto(
                "Valid Realm",
                "Valid description",
                new RealmAttributesDto("Cold", 101, true)),
            "Attributes.MagicDensity"
        ];

        yield return
        [
            new CreateRealmDto(
                "Valid Realm",
                "Valid description",
                new RealmAttributesDto(new string('a', 256), 50, true)),
            "Attributes.Climate"
        ];
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task ShouldRejectInvalidData_WhenCreating(
        CreateRealmDto request,
        string field)
    {
        var response = await Client.PostAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(field);

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task ShouldRejectInvalidData_WhenUpdating(
        CreateRealmDto invalidData,
        string field)
    {
        var request = new UpdateRealmDto(
            _firstRealm.Id.Value,
            invalidData.Name,
            invalidData.Description,
            invalidData.Attributes);

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(field);

        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(realm => realm.Id == _firstRealm.Id);

        stored.Name.Should().Be(_firstRealm.Name);
        stored.Description.Should().Be(_firstRealm.Description);
        stored.Attributes.Should().BeEquivalentTo(_firstRealm.Attributes);
        stored.UpdatedAt.Should().BeNull();

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldUpdateRealm_AndPersistAttributes()
    {
        var before = await Context.Realms.AsNoTracking()
            .SingleAsync(realm => realm.Id == _firstRealm.Id);

        var request = new UpdateRealmDto(
            _firstRealm.Id.Value,
            "Updated Ember Realm",
            "Updated realm description.",
            new RealmAttributesDto("Temperate", 40, false));

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var realm = await response.Content.ReadFromJsonAsync<RealmDto>();

        realm.Should().NotBeNull();
        realm!.Id.Should().Be(request.Id);
        realm.Name.Should().Be(request.Name);
        realm.Description.Should().Be(request.Description);
        realm.Attributes.Should().BeEquivalentTo(request.Attributes);
        realm.UpdatedAt.Should().NotBeNull();

        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(value => value.Id == _firstRealm.Id);

        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Attributes.Climate.Should().Be("Temperate");
        stored.Attributes.MagicDensity.Should().Be(40);
        stored.Attributes.IsAccessibleToHumans.Should().BeFalse();
        stored.CreatedAt.Should().Be(before.CreatedAt);
        stored.UpdatedAt.Should().NotBeNull();
        stored.UpdatedAt!.Value.Should().BeCloseTo(
            realm.UpdatedAt!.Value,
            TimeSpan.FromTicks(10));

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldAllowUpdatingRealmToItsOwnName()
    {
        var request = new UpdateRealmDto(
            _firstRealm.Id.Value,
            _firstRealm.Name,
            _firstRealm.Description,
            RealmAttributesDto.FromDomainModel(_firstRealm.Attributes));

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(realm => realm.Id == _firstRealm.Id);

        stored.Name.Should().Be(_firstRealm.Name);
        stored.Description.Should().Be(_firstRealm.Description);
        stored.Attributes.Should().BeEquivalentTo(_firstRealm.Attributes);
        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenUpdatingToAnotherRealmName()
    {
        var request = new UpdateRealmDto(
            _firstRealm.Id.Value,
            _secondRealm.Name,
            "This description must not be saved.",
            new RealmAttributesDto("Cold", 10, false));

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var stored = await Context.Realms.AsNoTracking()
            .SingleAsync(realm => realm.Id == _firstRealm.Id);

        stored.Name.Should().Be(_firstRealm.Name);
        stored.Description.Should().Be(_firstRealm.Description);
        stored.Attributes.Should().BeEquivalentTo(_firstRealm.Attributes);
        stored.UpdatedAt.Should().BeNull();

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingUnknownRealm()
    {
        var id = RealmId.New();
        var request = new UpdateRealmDto(
            id.Value,
            "Unknown Realm",
            "Valid description.");

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Realms.AnyAsync(realm => realm.Id == id))
            .Should().BeFalse();
        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyId_WhenUpdating()
    {
        var request = new UpdateRealmDto(
            Guid.Empty,
            "Valid Realm",
            "Valid description.");

        var response = await Client.PutAsJsonAsync("/realms", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Id");

        (await Context.Realms.CountAsync()).Should().Be(2);
        (await Context.Realms.AnyAsync(realm => realm.Name == request.Name))
            .Should().BeFalse();
    }

    [Fact]
    public async Task ShouldDeleteRealmWithoutCreatures()
    {
        var response = await Client.DeleteAsync(
            $"/realms/{_firstRealm.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Realms.AnyAsync(
            realm => realm.Id == _firstRealm.Id))
            .Should().BeFalse();

        (await Context.Realms.AnyAsync(
            realm => realm.Id == _secondRealm.Id))
            .Should().BeTrue();

        (await Context.Realms.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownRealm()
    {
        var response = await Client.DeleteAsync(
            $"/realms/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyId_WhenDeleting()
    {
        var response = await Client.DeleteAsync($"/realms/{Guid.Empty}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Id");

        (await Context.Realms.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenDeletingRealmWithCreature()
    {
        var creature = CreaturesTestData.FirstTestCreature(_firstRealm.Id);

        Context.Creatures.Add(creature);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var response = await Client.DeleteAsync(
            $"/realms/{_firstRealm.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await Context.Realms.AnyAsync(
            realm => realm.Id == _firstRealm.Id))
            .Should().BeTrue();

        var storedCreature = await Context.Creatures.AsNoTracking()
            .SingleAsync(value => value.Id == creature.Id);

        storedCreature.RealmId.Should().Be(_firstRealm.Id);
        (await Context.Realms.CountAsync()).Should().Be(2);
    }
}