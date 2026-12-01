using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

/// <summary>
/// Enables JavaScript negotiation for minimal API endpoints and groups.
/// </summary>
public static class JavaScriptEndpointConventionBuilderExtensions
{
    /// <summary>
    /// Makes an endpoint or a whole group return a JavaScript literal for clients that ask for
    /// <c language="http">Accept: text/javascript</c> or <c language="http">?format=js</c>, and JSON for everybody else. No controller,
    /// no MVC services and no change to the handler are required.
    /// </summary>
    /// <typeparam name="TBuilder">The endpoint convention builder type.</typeparam>
    /// <param name="builder">The endpoint or group builder.</param>
    /// <param name="formatterOptions">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the application's.</param>
    /// <returns>The same builder.</returns>
    public static TBuilder WithJavaScriptNegotiation<TBuilder>(
        this TBuilder builder,
        JavaScriptOutputFormatterOptions? formatterOptions = null,
        JsonSerializerOptions? serializerOptions = null)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        return builder.AddEndpointFilter(new JavaScriptNegotiationFilter(formatterOptions, serializerOptions));
    }
}
