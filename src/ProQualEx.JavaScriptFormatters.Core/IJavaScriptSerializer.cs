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
    /// Serializes a value, declaring it with a variable name derived from its runtime type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    string Serialize(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Serializes a value, declaring it with a variable name derived from an explicit type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="declaredType">The type the variable name is derived from, or null to infer it.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    string Serialize(object? value, Type? declaredType, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Serializes a value and declares it with the exact variable name given.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="variableName">The declaration name; an unusable name falls back to the default.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    string Serialize(object? value, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Parses a JSON document and writes it as a JavaScript object literal. A string passed here is always
    /// treated as JSON; cast it to <see cref="object"/> to write it as a string value instead.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    string Serialize(string json, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Parses a JSON document and writes it as a JavaScript object literal declared with the exact variable name given.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="variableName">The declaration name; an unusable name falls back to the default.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    string Serialize(string json, string variableName, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Serializes a value as UTF-8 bytes, without a byte order mark.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source as bytes.</returns>
    byte[] SerializeToUtf8Bytes(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null);

    /// <summary>
    /// Serializes a value and writes the UTF-8 result to a stream, leaving the stream open.
    /// </summary>
    /// <param name="output">The stream to write to.</param>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes once the bytes are written.</returns>
    Task SerializeToStreamAsync(
        Stream output,
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null,
        CancellationToken cancellationToken = default);
}
