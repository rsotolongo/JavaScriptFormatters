using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

internal static class JavaScriptQueryOptions
{
    internal const string MinimizedKey = "minimized";
    internal const string QuotedKey = "quoted";
    internal const string NameKey = "name";
    internal const string DeclarationKey = "declaration";
    internal const string ExportKey = "export";

    private static readonly string[] Keys = [MinimizedKey, QuotedKey, NameKey, DeclarationKey, ExportKey];

    internal static JavaScriptOutputFormatterOptions? Resolve(HttpContext context, JavaScriptOutputFormatterOptions? formatterOptions)
    {
        ArgumentNullException.ThrowIfNull(context);

        IQueryCollection query = context.Request.Query;
        JavaScriptOutputFormatterOptions? resolved = formatterOptions;
        if (Array.Exists(Keys, query.ContainsKey))
        {
            resolved = Copy(formatterOptions ?? new JavaScriptOutputFormatterOptions());
            Apply(query, resolved);
        }

        return resolved;
    }

    private static JavaScriptOutputFormatterOptions Copy(JavaScriptOutputFormatterOptions source)
    {
        return new JavaScriptOutputFormatterOptions
        {
            WriteCompacted = source.WriteCompacted,
            QuotePropertyNames = source.QuotePropertyNames,
            DeclarationKind = source.DeclarationKind,
            BindingName = source.BindingName,
            ExportAsDefault = source.ExportAsDefault,
        };
    }

    private static void Apply(IQueryCollection query, JavaScriptOutputFormatterOptions target)
    {
        target.BindingName = GetString(query, NameKey, target.BindingName);
        target.DeclarationKind = GetDeclarationKind(query, target.DeclarationKind);
        target.ExportAsDefault = GetBoolean(query, ExportKey, target.ExportAsDefault);
        target.QuotePropertyNames = GetBoolean(query, QuotedKey, target.QuotePropertyNames);
        target.WriteCompacted = GetBoolean(query, MinimizedKey, target.WriteCompacted);
    }

    private static bool GetBoolean(IQueryCollection query, string key, bool current)
    {
        return query.TryGetValue(key, out StringValues raw) && bool.TryParse(raw.ToString(), out bool value) ? value : current;
    }

    private static JavaScriptDeclarationKind GetDeclarationKind(IQueryCollection query, JavaScriptDeclarationKind current)
    {
        return query.TryGetValue(DeclarationKey, out StringValues raw) && TryParseDeclarationKind(raw.ToString(), out JavaScriptDeclarationKind kind) ? kind : current;
    }

    // Enum.TryParse also accepts numbers, which would let ?declaration=1 pick a member by ordinal.
    private static bool TryParseDeclarationKind(string text, out JavaScriptDeclarationKind kind)
    {
        return Enum.TryParse(text, ignoreCase: true, out kind) && string.Equals(kind.ToString(), text, StringComparison.OrdinalIgnoreCase);
    }

    private static string? GetString(IQueryCollection query, string key, string? current)
    {
        return query.TryGetValue(key, out StringValues raw) && !string.IsNullOrWhiteSpace(raw.ToString()) ? raw.ToString() : current;
    }
}
