using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

/// <summary>
/// Writes an action result as a JavaScript object literal, so the same endpoint can serve
/// <c language="javascript">const profile = { ... };</c> through <c language="http">Accept: text/javascript</c> or <c language="http">?format=js</c>.
/// </summary>
public class JavaScriptOutputFormatter : TextOutputFormatter
{
    private readonly IJavaScriptSerializer _serializer;
    private readonly JavaScriptOutputFormatterOptions _options;
    private readonly Func<JsonSerializerOptions?> _serializerOptionsAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="JavaScriptOutputFormatter"/> class.
    /// </summary>
    /// <param name="serializer">The serializer that writes the literal.</param>
    /// <param name="options">The formatter options.</param>
    public JavaScriptOutputFormatter(IJavaScriptSerializer serializer, JavaScriptOutputFormatterOptions options)
        : this(serializer, options, static () => null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="JavaScriptOutputFormatter"/> class.
    /// </summary>
    /// <param name="serializer">The serializer that writes the literal.</param>
    /// <param name="options">The formatter options.</param>
    /// <param name="serializerOptions">The JSON options reused to serialize the value.</param>
    public JavaScriptOutputFormatter(IJavaScriptSerializer serializer, JavaScriptOutputFormatterOptions options, JsonSerializerOptions serializerOptions)
        : this(serializer, options, CreateAccessor(serializerOptions))
    {
    }

    internal JavaScriptOutputFormatter(
        IJavaScriptSerializer serializer,
        JavaScriptOutputFormatterOptions options,
        Func<JsonSerializerOptions?> serializerOptionsAccessor)
    {
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(serializerOptionsAccessor);

        _serializer = serializer;
        _options = options;
        _serializerOptionsAccessor = serializerOptionsAccessor;

        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/javascript"));
        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("application/javascript"));
        SupportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
    }

    /// <inheritdoc />
    public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(selectedEncoding);

        return WriteBodyAsync(context, selectedEncoding);
    }

    private static Func<JsonSerializerOptions?> CreateAccessor(JsonSerializerOptions serializerOptions)
    {
        ArgumentNullException.ThrowIfNull(serializerOptions);

        return () => serializerOptions;
    }

    private async Task WriteBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        object? value = context.Object;
        Type objectType = context.ObjectType ?? value?.GetType() ?? typeof(object);
        JavaScriptMediaType.AdvertiseVary(context.HttpContext);
        string script = _serializer.Serialize(value, objectType, _options, _serializerOptionsAccessor());

        await context.HttpContext.Response
            .WriteAsync(script, selectedEncoding, context.HttpContext.RequestAborted)
            .ConfigureAwait(false);
    }
}
