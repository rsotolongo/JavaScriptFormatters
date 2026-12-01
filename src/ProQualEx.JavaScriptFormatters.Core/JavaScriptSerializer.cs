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
    /// Serializes a value as a JavaScript object literal. The binding name is
    /// <see cref="JavaScriptOutputFormatterOptions.BindingName"/> when set, otherwise it is derived from the type.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="formatterOptions">The literal options, or null for the defaults.</param>
    /// <param name="serializerOptions">The JSON options, or null to reuse the web defaults.</param>
    /// <param name="declaredType">The type the binding name is derived from, or null to use the runtime type of <paramref name="value"/>.</param>
    /// <returns>The JavaScript source.</returns>
    public static string Serialize(
        object? value,
        JavaScriptOutputFormatterOptions? formatterOptions = null,
        JsonSerializerOptions? serializerOptions = null,
        Type? declaredType = null)
    {
        return Write(value, declaredType ?? value?.GetType(), formatterOptions, serializerOptions);
    }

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
    public static string Serialize(string json, JavaScriptOutputFormatterOptions? formatterOptions = null, JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = JsonDocument.Parse(json);

        return Write(document.RootElement, typeof(object), formatterOptions, serializerOptions);
    }

    private static string Write(
        object? value,
        Type? declaredType,
        JavaScriptOutputFormatterOptions? formatterOptions,
        JsonSerializerOptions? serializerOptions)
    {
        JavaScriptOutputFormatterOptions outputOptions = formatterOptions ?? new JavaScriptOutputFormatterOptions();
        JsonSerializerOptions jsonOptions = serializerOptions ?? DefaultSerializerOptions;

        using JsonDocument document = JsonSerializer.SerializeToDocument(value, declaredType ?? typeof(object), jsonOptions);
        JavaScriptObjectWriter writer = new(outputOptions, jsonOptions);

        string declaration = BuildDeclaration(outputOptions, declaredType);

        return writer.Write(declaration, document.RootElement);
    }

    private static string BuildDeclaration(JavaScriptOutputFormatterOptions formatterOptions, Type? declaredType)
    {
        if (formatterOptions.ExportAsDefault)
        {
            return "export default ";
        }

        string keyword = formatterOptions.DeclarationKind switch
        {
            JavaScriptDeclarationKind.Const => "const",
            JavaScriptDeclarationKind.Let => "let",
            JavaScriptDeclarationKind.Var => "var",
            _ => "const",
        };

        string name = JavaScriptBindingName.Get(declaredType, formatterOptions.BindingName);

        return $"{keyword} {name} = ";
    }
}
