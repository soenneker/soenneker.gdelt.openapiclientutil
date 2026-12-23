using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Gdelt.HttpClients.Registrars;
using Soenneker.Gdelt.OpenApiClientUtil.Abstract;

namespace Soenneker.Gdelt.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class GdeltOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="GdeltOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddGdeltOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddGdeltOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IGdeltOpenApiClientUtil, GdeltOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="GdeltOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddGdeltOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddGdeltOpenApiHttpClientAsSingleton()
                .TryAddScoped<IGdeltOpenApiClientUtil, GdeltOpenApiClientUtil>();

        return services;
    }
}
