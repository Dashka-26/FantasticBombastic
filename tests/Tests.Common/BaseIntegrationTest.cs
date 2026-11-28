using Infrastructure.Persistence;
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

    public virtual Task InitializeAsync()
    {
        Client = Factory.CreateClient();

        _scope = Factory.Services.CreateScope();
        Context = _scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        return Task.CompletedTask;
    }

    public virtual Task DisposeAsync()
    {
        Client.Dispose();
        _scope?.Dispose();

        return Task.CompletedTask;
    }
}