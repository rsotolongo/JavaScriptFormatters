using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Primitives;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

// The framework's FormatFilter would also honor ?format=, but it applies to every format and answers
// 404 for unknown ones. This one only reacts to the formats registered by this package, so the JSON and
// XML behavior of an existing action is untouched.
internal sealed class JavaScriptFormatFilter : IResultFilter
{
    private readonly FormatterMappings _mappings;

    internal JavaScriptFormatFilter(FormatterMappings mappings)
    {
        _mappings = mappings;
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Result is not ObjectResult result
            || result.ContentTypes.Count is 1
            || !string.IsNullOrEmpty(context.HttpContext.Response.ContentType))
        {
            return;
        }

        if (!context.HttpContext.Request.Query.TryGetValue("format", out StringValues format))
        {
            return;
        }

        string? contentType = _mappings.GetMediaTypeMappingForFormat(format.ToString() ?? string.Empty);
        if (string.IsNullOrEmpty(contentType))
        {
            return;
        }

        result.ContentTypes.Clear();
        result.ContentTypes.Add(contentType);
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
    }
}
