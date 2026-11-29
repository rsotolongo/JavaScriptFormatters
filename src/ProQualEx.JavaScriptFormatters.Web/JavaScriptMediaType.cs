using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

internal static class JavaScriptMediaType
{
    internal const string Text = "text/javascript";
    internal const string Application = "application/javascript";
    internal const string Json = "application/json; charset=utf-8";
    internal const string ResponseContentType = "text/javascript; charset=utf-8";
    internal const string Format = "js";

    // First match wins; quality values are not ranked, unlike the MVC formatter, which lets
    // content negotiation pick the best representation.
    internal static bool IsRequested(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Request.Query.TryGetValue("format", out StringValues format)
            && string.Equals(format.ToString(), Format, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        foreach (string? header in context.Request.Headers.Accept)
        {
            if (header is null)
            {
                continue;
            }

            foreach (string range in header.Split(','))
            {
                string candidate = range;
                int parameter = candidate.IndexOf(';', StringComparison.Ordinal);
                if (parameter >= 0)
                {
                    candidate = candidate[..parameter];
                }

                candidate = candidate.Trim();
                if (string.Equals(candidate, Text, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(candidate, Application, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // Several representations share one URL, so caches must not reuse one body for every Accept value.
    internal static void AdvertiseVary(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        string? existing = context.Response.Headers.Vary;
        if (existing?.Contains("Accept", StringComparison.OrdinalIgnoreCase) is true)
        {
            return;
        }

        context.Response.Headers.Vary = string.IsNullOrEmpty(existing) ? "Accept" : $"{existing}, Accept";
    }
}
