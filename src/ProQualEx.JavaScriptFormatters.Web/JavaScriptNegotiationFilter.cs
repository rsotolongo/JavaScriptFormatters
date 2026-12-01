using System.Text.Json;
using Microsoft.AspNetCore.Http;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

internal sealed class JavaScriptNegotiationFilter(
    JavaScriptOutputFormatterOptions? formatterOptions,
    JsonSerializerOptions? serializerOptions) : IEndpointFilter
{
    // Endpoints that already chose a result (Results.Problem, TypedResults.Created, ...) are left alone,
    // because rewriting them would drop their status code and headers.
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        return NegotiateAsync(context, next);
    }

    private async ValueTask<object?> NegotiateAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        object? payload = await next(context).ConfigureAwait(false);
        JavaScriptMediaType.AdvertiseVary(context.HttpContext);

        if (payload is null or IResult)
        {
            return payload;
        }

        if (!JavaScriptMediaType.IsRequested(context.HttpContext))
        {
            return payload;
        }

        return new JavaScriptHttpResult<object>(payload, formatterOptions, serializerOptions, payload.GetType());
    }
}
