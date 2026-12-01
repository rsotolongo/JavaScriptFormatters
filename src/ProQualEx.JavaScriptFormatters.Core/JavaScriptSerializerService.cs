using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// The default <see cref="IJavaScriptSerializer"/>, which delegates to <see cref="JavaScriptSerializer"/>.
/// </summary>
public sealed class JavaScriptSerializerService : IJavaScriptSerializer
{
    /// <inheritdoc />
    public string Serialize(object? value, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null, Type? declaredType = null)
    {
        return JavaScriptSerializer.Serialize(value, formatterOptions, serializerOptions, declaredType);
    }

    /// <inheritdoc />
    public string Serialize(string json, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(json, formatterOptions, serializerOptions);
    }
}
