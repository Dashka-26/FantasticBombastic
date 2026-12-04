using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.Configure<StorageSettings>(
            configuration.GetSection(StorageSettings.SectionName));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryQueries, CategoryQueries>();

        services.AddScoped<IRealmRepository, RealmRepository>();
        services.AddScoped<IRealmQueries, RealmQueries>();

        services.AddScoped<ILoreRecordRepository, LoreRecordRepository>();
        services.AddScoped<ILoreRecordQueries, LoreRecordQueries>();

        services.AddScoped<ICreatureRepository, CreatureRepository>();
        services.AddScoped<ICreatureQueries, CreatureQueries>();

        services.AddScoped<IWriteFailureHandler, WriteFailureHandler>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        
        services.AddScoped<ICreatureImageRepository, CreatureImageRepository>();
        services.AddScoped<ICreatureImageQueries, CreatureImageQueries>();

        return services;
    }
}