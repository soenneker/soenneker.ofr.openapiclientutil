using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Ofr.HttpClients.Registrars;
using Soenneker.Ofr.OpenApiClientUtil.Abstract;

namespace Soenneker.Ofr.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class OfrOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="OfrOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddOfrOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddOfrOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IOfrOpenApiClientUtil, OfrOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="OfrOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddOfrOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddOfrOpenApiHttpClientAsSingleton()
                .TryAddScoped<IOfrOpenApiClientUtil, OfrOpenApiClientUtil>();

        return services;
    }
}
