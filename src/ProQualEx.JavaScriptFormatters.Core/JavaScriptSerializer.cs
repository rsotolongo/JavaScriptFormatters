using System.Text;
using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// Serializes any object as a JavaScript object literal, without content negotiation or ASP.NET Core. Use it
/// from console applications, background jobs and file generation; the ASP.NET Core integration in
/// <c language="csharp">ProQualEx.JavaScriptFormatters.Web</c> is built on top of it.
/// </summary>
public static class JavaScriptSerializer
{
    internal static readonly JsonSerializerOptions DefaultSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    /// <summary>
    /// Serializes a value, declaring it with a variable name derived from its runtime type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    public static string Serialize(object? value, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        return Serialize(value, value?.GetType(), options, serializerOptions);
    }

    /// <summary>
    /// Serializes a value, declaring it with a variable name derived from an explicit type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="declaredType">The type the variable name is derived from, or null to infer it.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    public static string Serialize(
        object? value,
        Type? declaredType,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null)
    {
        return Write(value, declaredType, variableName: null, options, serializerOptions);
    }

    /// <summary>
    /// Serializes a value and declares it with the exact variable name given, which is what a consumer
    /// expects when the type name is not the name you want in the script.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="variableName">The declaration name; an unusable name falls back to the default.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    public static string Serialize(
        object? value,
        string variableName,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(variableName);

        return Write(value, value?.GetType(), variableName, options, serializerOptions);
    }

    /// <summary>
    /// Parses a JSON document and writes it as a JavaScript object literal. A string passed here is always
    /// treated as JSON; cast it to <see cref="object"/> to write it as a string value instead.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    public static string Serialize(string json, JavaScriptOutputFormatterOptions? options = null, JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = JsonDocument.Parse(json);

        return Serialize(document.RootElement, typeof(object), options, serializerOptions);
    }

    /// <summary>
    /// Parses a JSON document and writes it as a JavaScript object literal declared with the exact variable name given.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="variableName">The declaration name; an unusable name falls back to the default.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    public static string Serialize(
        string json,
        string variableName,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = JsonDocument.Parse(json);

        return Serialize(document.RootElement, variableName, options, serializerOptions);
    }

    /// <summary>
    /// Serializes a value as UTF-8 bytes, without a byte order mark.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <returns>The JavaScript source as bytes.</returns>
    public static byte[] SerializeToUtf8Bytes(
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null)
    {
        return Encoding.UTF8.GetBytes(Serialize(value, options, serializerOptions));
    }

    /// <summary>
    /// Serializes a value and writes the UTF-8 result to a stream, leaving the stream open.
    /// </summary>
    /// <param name="output">The stream to write to.</param>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes once the bytes are written.</returns>
    public static Task SerializeToStreamAsync(
        Stream output,
        object? value,
        JavaScriptOutputFormatterOptions? options = null,
        JsonSerializerOptions? serializerOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(output);

        return WriteToStreamAsync(output, value, options, serializerOptions, cancellationToken);
    }

    private static string Write(
        object? value,
        Type? declaredType,
        string? variableName,
        JavaScriptOutputFormatterOptions? options,
        JsonSerializerOptions? serializerOptions)
    {
        JavaScriptOutputFormatterOptions literalOptions = options ?? new JavaScriptOutputFormatterOptions();
        JsonSerializerOptions json = serializerOptions ?? DefaultSerializerOptions;

        using JsonDocument document = JsonSerializer.SerializeToDocument(value, declaredType ?? typeof(object), json);
        JavaScriptObjectWriter writer = new(literalOptions, json);

        return writer.Write(BuildDeclaration(literalOptions, declaredType, variableName), document.RootElement);
    }

    private static async Task WriteToStreamAsync(
        Stream output,
        object? value,
        JavaScriptOutputFormatterOptions? options,
        JsonSerializerOptions? serializerOptions,
        CancellationToken cancellationToken)
    {
        byte[] bytes = SerializeToUtf8Bytes(value, options, serializerOptions);
        await output.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
        await output.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string BuildDeclaration(JavaScriptOutputFormatterOptions options, Type? declaredType, string? variableName)
    {
        if (options.ExportAsDefault)
        {
            return "export default ";
        }

        string keyword = options.VariableKind switch
        {
            JavaScriptVariableKind.Const => "const",
            JavaScriptVariableKind.Let => "let",
            JavaScriptVariableKind.Var => "var",
            _ => "const",
        };

        string name = variableName is null
            ? JavaScriptVariableName.Get(declaredType, options.DefaultVariableName)
            : JavaScriptVariableName.Resolve(variableName, options.DefaultVariableName);

        return $"{keyword} {name} = ";
    }
}
