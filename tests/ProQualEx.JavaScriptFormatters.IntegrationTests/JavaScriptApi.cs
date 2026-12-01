using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.IntegrationTests.Models;
using ProQualEx.JavaScriptFormatters.Web;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

internal sealed class JavaScriptApi : IAsyncDisposable
{
    private readonly WebApplication _application;

    private JavaScriptApi(WebApplication application, HttpClient client)
    {
        _application = application;
        Client = client;
    }

    internal HttpClient Client { get; }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _application.StopAsync(_application.Lifetime.ApplicationStopping).ConfigureAwait(false);
        await _application.DisposeAsync().ConfigureAwait(false);
    }

    internal static async Task<JavaScriptApi> CreateAsync(
        Action<JavaScriptOutputFormatterOptions>? configureOptions = null,
        Action<JsonOptions>? configureJson = null,
        Action<IServiceCollection>? configureServices = null)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        configureServices?.Invoke(builder.Services);

        IMvcBuilder mvc = builder.Services
            .AddControllers()
            .AddXmlSerializerFormatters()
            .AddApplicationPart(typeof(ProfileController).Assembly);

        mvc = configureOptions is null
            ? mvc.AddJavaScriptFormatters()
            : mvc.AddJavaScriptFormatters(configureOptions);

        if (configureJson is not null)
        {
            mvc.AddJsonOptions(configureJson);
        }

        WebApplication app = builder.Build();
        app.Urls.Add("http://127.0.0.1:0");
        app.MapControllers();
        await app.StartAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);

        return new JavaScriptApi(app, new HttpClient { BaseAddress = new Uri(GetAddress(app), UriKind.Absolute) });
    }

    private static string GetAddress(WebApplication application)
    {
        IServerAddressesFeature? addresses = application
            .Services
            .GetRequiredService<IServer>()
            .Features
            .Get<IServerAddressesFeature>();

        string? address = addresses?.Addresses.FirstOrDefault();

        return address ?? throw new InvalidOperationException("The test host did not bind to an address.");
    }
}
