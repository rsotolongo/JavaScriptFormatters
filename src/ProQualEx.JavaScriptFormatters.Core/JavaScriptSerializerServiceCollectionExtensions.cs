using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// Registers the JavaScript serializer with dependency injection.
/// </summary>
public static class JavaScriptSerializerServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IJavaScriptSerializer"/> as a singleton backed by <see cref="JavaScriptSerializerService"/>,
    /// unless a serializer is already registered.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddJavaScriptSerializer(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IJavaScriptSerializer, JavaScriptSerializerService>();

        return services;
    }
}
