using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.IntegrationTests.Models;
using ProQualEx.JavaScriptFormatters.Web;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

// Hosts the package with minimal APIs only: no AddControllers, no MVC services anywhere.
internal sealed class MinimalJavaScriptApi : IAsyncDisposable
{
    private readonly WebApplication _application;

    private MinimalJavaScriptApi(WebApplication application, HttpClient client)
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

    internal static async Task<MinimalJavaScriptApi> CreateAsync(
        Action<Microsoft.AspNetCore.Http.Json.JsonOptions>? configureJson = null,
        JavaScriptOutputFormatterOptions? formatterOptions = null,
        Action<IServiceCollection>? configureServices = null)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        configureServices?.Invoke(builder.Services);
        builder.Services.AddJavaScriptSerializer();

        if (configureJson is not null)
        {
            builder.Services.Configure(configureJson);
        }

        WebApplication app = builder.Build();

        app
            .MapGet("api/single", static () => new Address("Anytown", "CA"))
            .WithJavaScriptNegotiation(formatterOptions);

        RouteGroupBuilder group = app.MapGroup("api/group").WithJavaScriptNegotiation(formatterOptions);
        group.MapGet("address", static () => new Address("Otherwhere", "NY"));

        app.MapGet("api/explicit", static () => new Address("Third", "TX").ToJavaScript());
        app.MapGet("api/missing", static () => Results.NotFound());

        await app.StartAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);

        return new MinimalJavaScriptApi(app, new HttpClient { BaseAddress = new Uri(GetAddress(app), UriKind.Absolute) });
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
