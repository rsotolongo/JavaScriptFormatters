using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// The default <see cref="IJavaScriptSerializer"/>, which delegates to <see cref="JavaScriptSerializer"/>.
/// </summary>
public sealed class JavaScriptSerializerService : IJavaScriptSerializer
{
    /// <inheritdoc />
    public string Serialize(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(value, options, serializerOptions);
    }

    /// <inheritdoc />
    public string Serialize(object? value, Type? declaredType, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(value, declaredType, options, serializerOptions);
    }

    /// <inheritdoc />
    public string Serialize(object? value, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(value, variableName, options, serializerOptions);
    }

    /// <inheritdoc />
    public string Serialize(string json, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(json, options, serializerOptions);
    }

    /// <inheritdoc />
    public string Serialize(string json, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.Serialize(json, variableName, options, serializerOptions);
    }

    /// <inheritdoc />
    public byte[] SerializeToUtf8Bytes(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return JavaScriptSerializer.SerializeToUtf8Bytes(value, options, serializerOptions);
    }

    /// <inheritdoc />
    public Task SerializeToStreamAsync(
        Stream output,
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null,
        CancellationToken cancellationToken = default)
    {
        return JavaScriptSerializer.SerializeToStreamAsync(output, value, options, serializerOptions, cancellationToken);
    }
}
