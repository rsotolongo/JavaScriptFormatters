using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

/// <summary>
/// Turns any payload into a result that serves JSON by default and a JavaScript literal on request.
/// </summary>
public static class JavaScriptValueExtensions
{
    /// <summary>
    /// Wraps the value so an endpoint returns JSON unless the client asks for
    /// <c language="http">Accept: text/javascript</c> or <c language="http">?format=js</c>.
    /// </summary>
    /// <typeparam name="TValue">The payload type.</typeparam>
    /// <param name="value">The payload.</param>
    /// <param name="formatterOptions">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the application's.</param>
    /// <returns>A result to return from a minimal API endpoint.</returns>
    public static JavaScriptHttpResult<TValue> ToJavaScript<TValue>(
        this TValue value,
        JavaScriptOutputFormatterOptions? formatterOptions = null,
        JsonSerializerOptions? serializerOptions = null)
    {
        return new JavaScriptHttpResult<TValue>(value, formatterOptions, serializerOptions);
    }
}
