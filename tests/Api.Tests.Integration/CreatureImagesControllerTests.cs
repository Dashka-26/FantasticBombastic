using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Api.Dtos.CreatureImages;
using Domain.Categories;
using Domain.CreatureImages;
using Domain.Creatures;
using Domain.Realms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class CreatureImagesControllerTests : BaseIntegrationTest
{
    private readonly Realm _realm;
    private readonly Category _category;
    private readonly Creature _creature;
    private readonly CreatureImage _existingImage;

    public CreatureImagesControllerTests(IntegrationTestWebFactory factory)
        : base(factory)
    {
        _realm = CreaturesTestData.FirstTestRealm();
        _category = CreaturesTestData.FirstTestCategory();
        _creature = CreaturesTestData.FirstTestCreature(_realm.Id);
        _existingImage = CreatureImagesTestData.FirstTestImage(_creature.Id);
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await ClearDatabaseAsync();

        Context.Realms.Add(_realm);
        Context.Categories.Add(_category);
        Context.Creatures.Add(_creature);
        Context.CreatureCategories.Add(CreatureCategory.New(_creature.Id, _category.Id));
        Context.CreatureImages.Add(_existingImage);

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
    public async Task ShouldGetCreatureImages_WhenCreatureExists()
    {
        // Act
        var response = await Client.GetAsync($"/creatures/{_creature.Id.Value}/images");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var images = await response.Content.ReadFromJsonAsync<List<CreatureImageDto>>();
        images.Should().NotBeNull();
        images!.Should().ContainSingle(i => i.Id == _existingImage.Id.Value);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenGettingImagesForUnknownCreature()
    {
        // Act
        var response = await Client.GetAsync($"/creatures/{Guid.NewGuid()}/images");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUploadImage_AndPersistRecordAndFileOnDisk()
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        var fileBytes = Encoding.UTF8.GetBytes("fake-png-binary-content");
        using var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", "dragon-scale.png");

        // Act
        var response = await Client.PostAsync(
            $"/creatures/{_creature.Id.Value}/images",
            form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var uploaded = await response.Content.ReadFromJsonAsync<CreatureImageDto>();
        uploaded.Should().NotBeNull();
        uploaded!.OriginalName.Should().Be("dragon-scale.png");
        uploaded.CreatureId.Should().Be(_creature.Id.Value);

        Context.ChangeTracker.Clear();
        var dbImage = await Context.CreatureImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == new CreatureImageId(uploaded.Id));

        dbImage.Should().NotBeNull();

        var expectedFilePath = Path.Combine(
            Factory.StorageBasePath,
            dbImage!.GetStoragePath());

        File.Exists(expectedFilePath).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUploadingImageToUnknownCreature()
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(fileContent, "file", "unknown.jpg");

        // Act
        var response = await Client.PostAsync(
            $"/creatures/{Guid.NewGuid()}/images",
            form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenUploadingUnsupportedExtension()
    {
        // Arrange
        using var form = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent("malicious text"u8.ToArray());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        form.Add(fileContent, "file", "notes.txt");

        // Act
        var response = await Client.PostAsync(
            $"/creatures/{_creature.Id.Value}/images",
            form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldDeleteImage_AndRemoveFromDatabaseAndStorage()
    {
        // Arrange
        var physicalPath = Path.Combine(
            Factory.StorageBasePath,
            _existingImage.GetStoragePath());
        Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);
        await File.WriteAllTextAsync(physicalPath, "test-image-data");

        // Act
        var response = await Client.DeleteAsync(
            $"/creatures/{_creature.Id.Value}/images/{_existingImage.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var existsInDb = await Context.CreatureImages
            .AnyAsync(i => i.Id == _existingImage.Id);

        existsInDb.Should().BeFalse();
        File.Exists(physicalPath).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownImage()
    {
        // Act
        var response = await Client.DeleteAsync(
            $"/creatures/{_creature.Id.Value}/images/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}