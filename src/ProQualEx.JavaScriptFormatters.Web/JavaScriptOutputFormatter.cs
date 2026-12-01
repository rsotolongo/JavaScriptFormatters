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
    private readonly JavaScriptOutputFormatterOptions _formatterOptions;
    private readonly Func<JsonSerializerOptions?> _serializerOptionsAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="JavaScriptOutputFormatter"/> class.
    /// </summary>
    /// <param name="serializer">The serializer that writes the literal.</param>
    /// <param name="formatterOptions">The formatter options.</param>
    public JavaScriptOutputFormatter(IJavaScriptSerializer serializer, JavaScriptOutputFormatterOptions formatterOptions)
        : this(serializer, formatterOptions, static () => null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="JavaScriptOutputFormatter"/> class.
    /// </summary>
    /// <param name="serializer">The serializer that writes the literal.</param>
    /// <param name="formatterOptions">The formatter options.</param>
    /// <param name="serializerOptions">The JSON options reused to serialize the value.</param>
    public JavaScriptOutputFormatter(IJavaScriptSerializer serializer, JavaScriptOutputFormatterOptions formatterOptions, JsonSerializerOptions serializerOptions)
        : this(serializer, formatterOptions, CreateAccessor(serializerOptions))
    {
    }

    internal JavaScriptOutputFormatter(
        IJavaScriptSerializer serializer,
        JavaScriptOutputFormatterOptions formatterOptions,
        Func<JsonSerializerOptions?> serializerOptionsAccessor)
    {
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(formatterOptions);
        ArgumentNullException.ThrowIfNull(serializerOptionsAccessor);

        _serializer = serializer;
        _formatterOptions = formatterOptions;
        _serializerOptionsAccessor = serializerOptionsAccessor;

        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/javascript"));
        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("application/javascript"));
        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        SupportedEncodings.Add(encoding);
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
        string script = _serializer.Serialize(
            value, JavaScriptQueryOptions.Resolve(context.HttpContext, _formatterOptions), _serializerOptionsAccessor(), objectType);

        await context.HttpContext.Response
            .WriteAsync(script, selectedEncoding, context.HttpContext.RequestAborted)
            .ConfigureAwait(false);
    }
}
