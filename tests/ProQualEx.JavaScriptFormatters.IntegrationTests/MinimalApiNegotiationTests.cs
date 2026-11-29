using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public class MinimalApiNegotiationTests
{
    [Fact]
    public async Task EndpointWithoutMvcReturnsJsonByDefaultAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/single", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.Equal(
            // lang=json
            """{"city":"Anytown","state":"CA"}""",
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task FormatJsQueryReturnsJavaScriptLiteralAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join('\n', "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            body);
    }

    [Fact]
    public async Task AcceptHeaderReturnsJavaScriptLiteralAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/single", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/javascript"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("text/javascript; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.StartsWith("const address = {", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task WildcardAcceptKeepsJsonAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/single", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GroupConventionNegotiatesEveryEndpointAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        string body = await api.Client.GetStringAsync(
            new Uri("api/group/address?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("const address = {", body, StringComparison.Ordinal);
        Assert.Contains("city: \"Otherwhere\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExplicitToJavaScriptEndpointNegotiatesAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        string json = await api.Client.GetStringAsync(
            new Uri("api/explicit", UriKind.Relative), TestContext.Current.CancellationToken);
        string js = await api.Client.GetStringAsync(
            new Uri("api/explicit?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith("{\"city\":\"Third", json, StringComparison.Ordinal);
        Assert.StartsWith("const address = {", js, StringComparison.Ordinal);
    }

    [Fact]
    public async Task JsonRepresentationAlsoAdvertisesVaryAcceptAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/single", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("Accept", string.Join(',', response.Headers.Vary), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EndpointsReturningResultsAreLeftAloneAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/missing?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ApplicationJsonOptionsAreReusedAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            static options => options.SerializerOptions.PropertyNamingPolicy = null);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("City: \"Anytown\"", body, StringComparison.Ordinal);
        Assert.Contains("State: \"CA\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RegisteredSerializerWritesMinimalEndpointsAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            configureServices: static services => services.AddSingleton<IJavaScriptSerializer, StubJavaScriptSerializer>());

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(StubJavaScriptSerializer.Output, body);
    }

    [Fact]
    public async Task LiteralOptionsApplyToMinimalEndpointsAsync()
    {
        await using MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            literalOptions: new JavaScriptOutputFormatterOptions { WriteIndented = false, VariableKind = JavaScriptVariableKind.Let });

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("\n", body, StringComparison.Ordinal);
        Assert.Equal("let address = {city:\"Anytown\",state:\"CA\"};", body);
    }
}
