using Microsoft.Extensions.DependencyInjection;

namespace Api.Modules;

public static class SetupModule
{
    public const string CorsPolicyName = "DefaultCorsPolicy";

    public static IServiceCollection AddApiServices(
        this IServiceCollection services)
    {
        services.AddCors(options =>
            options.AddPolicy(CorsPolicyName, policy =>
                policy.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod()));

        return services;
    }
}