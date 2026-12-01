using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

internal sealed class StubJavaScriptSerializer : IJavaScriptSerializer
{
    internal const string Output = "const stub = true;";

    public string Serialize(object? value, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null, Type? declaredType = null)
    {
        return Output;
    }

    public string Serialize(string json, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null)
    {
        throw new NotSupportedException();
    }
}
