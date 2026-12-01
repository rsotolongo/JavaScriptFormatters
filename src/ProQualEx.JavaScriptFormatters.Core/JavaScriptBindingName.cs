using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

internal static class JavaScriptBindingName
{
    internal static string Get(Type? objectType, string? bindingName)
    {
        string derived = JsonNamingPolicy.CamelCase.ConvertName(GetCandidate(objectType));
        string name = bindingName is not null && JavaScriptIdentifierPolicy.IsIdentifier(bindingName) ? bindingName : derived;

        return JavaScriptIdentifierPolicy.IsIdentifier(name) ? name : JavaScriptOutputFormatterOptions.FallbackBindingName;
    }

    private static string GetCandidate(Type? objectType)
    {
        Type? type = objectType is null ? null : Nullable.GetUnderlyingType(objectType) ?? objectType;
        if (type is null || type == typeof(object) || type.IsPrimitive || type.Namespace is null or "System")
        {
            // Scalars, framework types and compiler generated shapes carry no useful binding name.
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
