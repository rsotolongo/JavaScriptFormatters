using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ProQualEx.JavaScriptFormatters.Core;

namespace ProQualEx.JavaScriptFormatters.Web;

/// <summary>
/// Registers the JavaScript output formatter with MVC.
/// </summary>
public static class JavaScriptFormatterMvcBuilderExtensions
{
    /// <summary>
    /// Adds the JavaScript output formatter, negotiated through <c language="http">Accept: text/javascript</c>
    /// or <c language="http">?format=js</c>, without changing the JSON or XML formatters.
    /// </summary>
    /// <param name="builder">The MVC builder.</param>
    /// <returns>The same builder.</returns>
    public static IMvcBuilder AddJavaScriptFormatters(this IMvcBuilder builder)
    {
        return builder.AddJavaScriptFormatters(static _ => { });
    }

    /// <summary>
    /// Adds the JavaScript output formatter and configures how it writes literals.
    /// </summary>
    /// <param name="builder">The MVC builder.</param>
    /// <param name="configureOptions">The configuration callback.</param>
    /// <returns>The same builder.</returns>
    public static IMvcBuilder AddJavaScriptFormatters(this IMvcBuilder builder, Action<JavaScriptOutputFormatterOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(configureOptions);

        builder.Services.AddJavaScriptSerializer();
        builder.Services.Configure(configureOptions);
        builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigureOptions<MvcOptions>, JavaScriptFormatterConfigureOptions>());

        return builder;
    }
}
