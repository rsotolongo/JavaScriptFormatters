using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// Serializes values and JSON documents as JavaScript object literals. Register it with
/// <see cref="JavaScriptSerializerServiceCollectionExtensions.AddJavaScriptSerializer"/> and inject it
/// instead of calling <see cref="JavaScriptSerializer"/> directly, so consumers can substitute it in tests.
/// </summary>
public interface IJavaScriptSerializer
{
    /// <summary>
    /// Serializes a value as a JavaScript object literal. The binding name is
    /// <see cref="JavaScriptOutputFormatterOptions.BindingName"/> when set, otherwise it is derived from the type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="formatterOptions">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <param name="declaredType">The type the binding name is derived from, or null to use the runtime type of <paramref name="value"/>.</param>
    /// <returns>The JavaScript source.</returns>
    string Serialize(object? value, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null, Type? declaredType = null);

    /// <summary>
    /// Parses a JSON document and writes it as a JavaScript object literal. A string passed here is always
    /// treated as JSON; cast it to <see cref="object"/> to write it as a string value instead. The binding name is
    /// <see cref="JavaScriptOutputFormatterOptions.BindingName"/> when set, otherwise
    /// <see cref="JavaScriptOutputFormatterOptions.FallbackBindingName"/>.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="formatterOptions">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    string Serialize(string json, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null);
}
