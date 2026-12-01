using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

/// <summary>
/// A minimal API result that returns <see cref="Results"/>-style JSON by default, or a JavaScript object
/// literal when the client asks for it with <c language="http">Accept: text/javascript</c> or <c language="http">?format=js</c>. It needs
/// no MVC services and no endpoint filter.
/// </summary>
/// <typeparam name="TValue">The payload type.</typeparam>
/// <param name="value">The payload.</param>
/// <param name="formatterOptions">The literal options, or null for the defaults.</param>
/// <param name="serializerOptions">The JSON options, or null to reuse the application's.</param>
/// <param name="declaredType">The type the binding name is derived from, or null to use <typeparamref name="TValue"/>.</param>
public sealed class JavaScriptHttpResult<TValue>(
    TValue value,
    JavaScriptOutputFormatterOptions? formatterOptions = null,
    JsonSerializerOptions? serializerOptions = null,
    Type? declaredType = null) : IResult, IValueHttpResult, IValueHttpResult<TValue>
{
    /// <inheritdoc />
    public TValue Value => value;

    /// <inheritdoc />
    object? IValueHttpResult.Value => Value;

    /// <inheritdoc />
    public Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        return WriteAsync(httpContext);
    }

    private static JsonSerializerOptions? ResolveJsonOptions(HttpContext httpContext)
    {
        return httpContext
            .RequestServices
            .GetService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>()
            ?.Value
            .SerializerOptions;
    }

    private async Task WriteAsync(HttpContext httpContext)
    {
        CancellationToken cancellationToken = httpContext.RequestAborted;
        JsonSerializerOptions? json = serializerOptions ?? ResolveJsonOptions(httpContext);
        JavaScriptMediaType.AdvertiseVary(httpContext);

        if (!JavaScriptMediaType.IsRequested(httpContext))
        {
            await httpContext.Response.WriteAsJsonAsync(value, json, JavaScriptMediaType.Json, cancellationToken).ConfigureAwait(false);
            return;
        }

        IJavaScriptSerializer serializer = httpContext.RequestServices.GetRequiredService<IJavaScriptSerializer>();
        string script = serializer.Serialize(
            value, JavaScriptQueryOptions.Resolve(httpContext, formatterOptions), json, declaredType ?? typeof(TValue));
        httpContext.Response.ContentType = JavaScriptMediaType.ResponseContentType;
        await httpContext.Response.WriteAsync(script, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
    }
}
