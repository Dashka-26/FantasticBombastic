using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest
    : IClassFixture<IntegrationTestWebFactory>, IAsyncLifetime
{
    private IServiceScope? _scope;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        Factory = factory;
    }

    protected IntegrationTestWebFactory Factory { get; }

    protected HttpClient Client { get; private set; } = null!;

    protected ApplicationDbContext Context { get; private set; } = null!;

    protected TestNotificationService NotificationService => Factory.NotificationService;

    public virtual Task InitializeAsync()
    {
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        _scope = Factory.Services.CreateScope();
        Context = _scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        return Task.CompletedTask;
    }

    protected async Task ClearDatabaseAsync()
    {
        Context.LoreRecords.RemoveRange(Context.LoreRecords);
        Context.CreatureImages.RemoveRange(Context.CreatureImages);
        Context.CreatureCategories.RemoveRange(Context.CreatureCategories);
        Context.Creatures.RemoveRange(Context.Creatures);
        Context.Categories.RemoveRange(Context.Categories);
        Context.Realms.RemoveRange(Context.Realms);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        NotificationService.Clear();
    }

    public virtual Task DisposeAsync()
    {
        Client.Dispose();
        _scope?.Dispose();

        return Task.CompletedTask;
    }
}