using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Tests;

internal static class JavaScriptWriterHarness
{
    internal const string DefaultDeclaration = "const value = ";

    // JsonSerializerOptions caches the metadata it builds, so one instance is shared by every test instead
    // of being created per serialization.
    internal static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    internal static string Write(
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null,
        string declaration = DefaultDeclaration)
    {
        JavaScriptOutputFormatterOptions formatterOptions = options ?? new JavaScriptOutputFormatterOptions();
        JsonSerializerOptions jsonOptions = serializerOptions ?? WebJsonOptions;

        using JsonDocument document = JsonSerializer.SerializeToDocument(value, value?.GetType() ?? typeof(object), jsonOptions);

        return new JavaScriptObjectWriter(formatterOptions, jsonOptions).Write(declaration, document.RootElement);
    }

    // The writer always emits \n, so expected text is assembled the same way instead of relying on
    // the source file's line endings.
    internal static string Lines(params string[] values)
    {
        return string.Join('\n', values);
    }
}
