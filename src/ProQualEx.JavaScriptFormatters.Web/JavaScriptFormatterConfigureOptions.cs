using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

internal sealed class JavaScriptFormatterConfigureOptions(
    IJavaScriptSerializer serializer,
    IOptions<JavaScriptOutputFormatterOptions> formatterOptions,
    IOptionsMonitor<JsonOptions> jsonOptions) : IConfigureOptions<MvcOptions>
{
    public void Configure(MvcOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // Appended after the JSON formatter, so JSON stays the default when nothing is negotiated.
        options.OutputFormatters.Add(
            new JavaScriptOutputFormatter(serializer, formatterOptions.Value, () => jsonOptions.CurrentValue.JsonSerializerOptions));
        options.FormatterMappings.SetMediaTypeMappingForFormat("js", "text/javascript");
        options.Filters.Add(new JavaScriptFormatFilter(options.FormatterMappings));
    }
}
