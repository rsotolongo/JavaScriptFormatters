using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

internal static class JavaScriptVariableName
{
    internal static string Get(Type? objectType, string defaultName)
    {
        string name = JsonNamingPolicy.CamelCase.ConvertName(GetCandidate(objectType));

        return JavaScriptIdentifierPolicy.IsIdentifier(name) ? name : Resolve(defaultName);
    }

    // An explicitly requested name is kept only when it can legally be a binding name.
    internal static string Resolve(string name, string defaultName)
    {
        return JavaScriptIdentifierPolicy.IsIdentifier(name) ? name : Resolve(defaultName);
    }

    private static string Resolve(string defaultName)
    {
        return JavaScriptIdentifierPolicy.IsIdentifier(defaultName)
            ? defaultName
            : JavaScriptOutputFormatterOptions.FallbackVariableName;
    }

    private static string GetCandidate(Type? objectType)
    {
        Type? type = objectType is null ? null : Nullable.GetUnderlyingType(objectType) ?? objectType;
        if (type is null || type == typeof(object) || type.IsPrimitive || type.Namespace is null or "System")
        {
            // Scalars, framework types and compiler generated shapes carry no useful variable name.
            return string.Empty;
        }

        if (type.IsArray)
        {
            type = type.GetElementType() ?? type;
        }

        string name = type.Name;
        int arity = name.IndexOf('`', StringComparison.Ordinal);
        if (arity > 0)
        {
            name = name[..arity];
        }

        return name.StartsWith('<', StringComparison.Ordinal) ? string.Empty : name.Trim('[', ']', '&');
    }
}
