using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

internal sealed class StubJavaScriptSerializer : IJavaScriptSerializer
{
    internal const string Output = "const stub = true;";

    public string Serialize(object? value, Type? declaredType, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return Output;
    }

    public string Serialize(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }

    public string Serialize(object? value, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }

    public string Serialize(string json, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }

    public string Serialize(string json, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }

    public byte[] SerializeToUtf8Bytes(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }

    public Task SerializeToStreamAsync(
        Stream output,
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException();
    }
}
