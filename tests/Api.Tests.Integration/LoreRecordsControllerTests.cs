using System.Net;
using System.Net.Http.Json;
using Api.Dtos.LoreRecords;
using Domain.Creatures;
using Domain.LoreRecords;
using Domain.Realms;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class LoreRecordsControllerTests : BaseIntegrationTest
{
    private readonly Realm _realm;
    private readonly Creature _firstCreature;
    private readonly Creature _secondCreature;
    private readonly LoreRecord _firstRecord;
    private readonly LoreRecord _secondRecord;

    public LoreRecordsControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _realm = RealmsTestData.FirstTestRealm();

        _firstCreature = CreaturesTestData.FirstTestCreature(_realm.Id);
        _secondCreature = CreaturesTestData.SecondTestCreature(_realm.Id);

        _firstRecord = LoreRecordsTestData.FirstTestRecord(
            _firstCreature.Id);

        _secondRecord = LoreRecordsTestData.SecondTestRecord(
            _secondCreature.Id);
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await ClearDatabaseAsync();

        Context.Realms.Add(_realm);
        Context.Creatures.AddRange(_firstCreature, _secondCreature);
        Context.LoreRecords.AddRange(_firstRecord, _secondRecord);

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
    public async Task ShouldGetOnlyRecordsOfRequestedCreature()
    {
        var response = await Client.GetAsync(
            $"/creatures/{_firstCreature.Id.Value}/records");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var records = await response.Content
            .ReadFromJsonAsync<List<LoreRecordDto>>();

        records.Should().NotBeNull();
        records!.Should().ContainSingle();

        var record = records.Single();

        record.Id.Should().Be(_firstRecord.Id.Value);
        record.CreatureId.Should().Be(_firstCreature.Id.Value);
        record.AuthorName.Should().Be(_firstRecord.AuthorName);
        record.Content.Should().Be(_firstRecord.Content);

        records.Should().NotContain(
            value => value.Id == _secondRecord.Id.Value);

        var stored = await Context.LoreRecords.AsNoTracking()
            .SingleAsync(value => value.Id == _firstRecord.Id);

        record.RecordedAt.Should().Be(stored.RecordedAt);
        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnEmptyList_WhenCreatureHasNoRecords()
    {
        var record = await Context.LoreRecords
            .SingleAsync(value => value.Id == _firstRecord.Id);

        Context.LoreRecords.Remove(record);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var response = await Client.GetAsync(
            $"/creatures/{_firstCreature.Id.Value}/records");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var records = await response.Content
            .ReadFromJsonAsync<List<LoreRecordDto>>();

        records.Should().NotBeNull();
        records!.Should().BeEmpty();

        (await Context.Creatures.AnyAsync(
            creature => creature.Id == _firstCreature.Id))
            .Should().BeTrue();

        (await Context.LoreRecords.AnyAsync(
            value => value.CreatureId == _firstCreature.Id))
            .Should().BeFalse();

        (await Context.LoreRecords.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingRecordsOfUnknownCreature()
    {
        var creatureId = CreatureId.New();

        var response = await Client.GetAsync(
            $"/creatures/{creatureId.Value}/records");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.Creatures.AnyAsync(
            creature => creature.Id == creatureId))
            .Should().BeFalse();

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldCreateRecord_AndPersistIt()
    {
        var request = new CreateLoreRecordDto(
            "New Researcher",
            "A new observation recorded during the expedition.");

        var response = await Client.PostAsJsonAsync(
            $"/creatures/{_firstCreature.Id.Value}/records",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var record = await response.Content
            .ReadFromJsonAsync<LoreRecordDto>();

        record.Should().NotBeNull();
        record!.Id.Should().NotBeEmpty();
        record.CreatureId.Should().Be(_firstCreature.Id.Value);
        record.AuthorName.Should().Be(request.AuthorName);
        record.Content.Should().Be(request.Content);

        var recordId = new LoreRecordId(record.Id);
        var stored = await Context.LoreRecords.AsNoTracking()
            .SingleAsync(value => value.Id == recordId);

        stored.CreatureId.Should().Be(_firstCreature.Id);
        stored.AuthorName.Should().Be(request.AuthorName);
        stored.Content.Should().Be(request.Content);
        stored.RecordedAt.Should().BeCloseTo(
            record.RecordedAt,
            TimeSpan.FromTicks(10));

        (await Context.LoreRecords.CountAsync()).Should().Be(3);
        (await Context.LoreRecords.CountAsync(
            value => value.CreatureId == _firstCreature.Id))
            .Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCreatingForUnknownCreature()
    {
        var creatureId = CreatureId.New();
        var request = new CreateLoreRecordDto(
            "Researcher",
            "An observation about an unknown creature.");

        var response = await Client.PostAsJsonAsync(
            $"/creatures/{creatureId.Value}/records",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
        (await Context.LoreRecords.AnyAsync(
            record => record.CreatureId == creatureId))
            .Should().BeFalse();
    }

    [Fact]
    public async Task ShouldRejectEmptyCreatureId_WhenCreating()
    {
        var request = new CreateLoreRecordDto(
            "Researcher",
            "A valid observation for identifier validation.");

        var response = await Client.PostAsJsonAsync(
            $"/creatures/{Guid.Empty}/records",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("CreatureId");

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    public static IEnumerable<object[]> InvalidRequests()
    {
        yield return
        [
            new CreateLoreRecordDto("", "Valid observation"),
            "AuthorName"
        ];

        yield return
        [
            new CreateLoreRecordDto("A", "Valid observation"),
            "AuthorName"
        ];

        yield return
        [
            new CreateLoreRecordDto(
                new string('a', 101),
                "Valid observation"),
            "AuthorName"
        ];

        yield return
        [
            new CreateLoreRecordDto("Researcher", ""),
            "Content"
        ];

        yield return
        [
            new CreateLoreRecordDto("Researcher", "Test"),
            "Content"
        ];

        yield return
        [
            new CreateLoreRecordDto(
                "Researcher",
                new string('a', 1001)),
            "Content"
        ];
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task ShouldRejectInvalidRecordData(
        CreateLoreRecordDto request,
        string field)
    {
        var response = await Client.PostAsJsonAsync(
            $"/creatures/{_firstCreature.Id.Value}/records",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey(field);

        (await Context.LoreRecords.CountAsync()).Should().Be(2);

        var stored = await Context.LoreRecords.AsNoTracking()
            .SingleAsync(record => record.Id == _firstRecord.Id);

        stored.AuthorName.Should().Be(_firstRecord.AuthorName);
        stored.Content.Should().Be(_firstRecord.Content);
    }

    [Fact]
    public async Task ShouldDeleteRecord_AndPreserveOtherRecords()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{_firstCreature.Id.Value}/records/{_firstRecord.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.LoreRecords.AnyAsync(
            record => record.Id == _firstRecord.Id))
            .Should().BeFalse();

        (await Context.LoreRecords.AnyAsync(
            record => record.Id == _secondRecord.Id))
            .Should().BeTrue();

        (await Context.Creatures.AnyAsync(
            creature => creature.Id == _firstCreature.Id))
            .Should().BeTrue();

        (await Context.LoreRecords.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownRecord()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{_firstCreature.Id.Value}/records/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingThroughAnotherCreature()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{_secondCreature.Id.Value}/records/{_firstRecord.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var stored = await Context.LoreRecords.AsNoTracking()
            .SingleAsync(record => record.Id == _firstRecord.Id);

        stored.CreatureId.Should().Be(_firstCreature.Id);
        stored.AuthorName.Should().Be(_firstRecord.AuthorName);
        stored.Content.Should().Be(_firstRecord.Content);

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingThroughUnknownCreature()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{Guid.NewGuid()}/records/{_firstRecord.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.LoreRecords.AnyAsync(
            record => record.Id == _firstRecord.Id))
            .Should().BeTrue();

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyCreatureId_WhenDeleting()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{Guid.Empty}/records/{_firstRecord.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("CreatureId");

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldRejectEmptyRecordId_WhenDeleting()
    {
        var response = await Client.DeleteAsync(
            $"/creatures/{_firstCreature.Id.Value}/records/{Guid.Empty}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("RecordId");

        (await Context.LoreRecords.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingRecordTwice()
    {
        var url =
            $"/creatures/{_firstCreature.Id.Value}/records/{_firstRecord.Id.Value}";

        var firstResponse = await Client.DeleteAsync(url);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var secondResponse = await Client.DeleteAsync(url);
        secondResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await Context.LoreRecords.AnyAsync(
            record => record.Id == _firstRecord.Id))
            .Should().BeFalse();

        (await Context.LoreRecords.CountAsync()).Should().Be(1);
    }
}