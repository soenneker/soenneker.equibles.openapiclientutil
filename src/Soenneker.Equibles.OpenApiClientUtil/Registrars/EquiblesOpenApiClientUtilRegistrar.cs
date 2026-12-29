using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Equibles.HttpClients.Registrars;
using Soenneker.Equibles.OpenApiClientUtil.Abstract;

namespace Soenneker.Equibles.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class EquiblesOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="EquiblesOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddEquiblesOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddEquiblesOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IEquiblesOpenApiClientUtil, EquiblesOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="EquiblesOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddEquiblesOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddEquiblesOpenApiHttpClientAsSingleton()
                .TryAddScoped<IEquiblesOpenApiClientUtil, EquiblesOpenApiClientUtil>();

        return services;
    }
}
