using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ProQualEx.JavaScriptFormatters;

internal sealed class JavaScriptFormatterConfigureOptions(
    IOptions<JavaScriptOutputFormatterOptions> formatterOptions,
    IOptionsMonitor<JsonOptions> jsonOptions) : IConfigureOptions<MvcOptions>
{
    public void Configure(MvcOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // Appended after the JSON formatter, so JSON stays the default when nothing is negotiated.
        options.OutputFormatters.Add(
            new JavaScriptOutputFormatter(formatterOptions.Value, () => jsonOptions.CurrentValue.JsonSerializerOptions));
        options.FormatterMappings.SetMediaTypeMappingForFormat("js", "text/javascript");
        options.Filters.Add(new JavaScriptFormatFilter(options.FormatterMappings));
    }
}
