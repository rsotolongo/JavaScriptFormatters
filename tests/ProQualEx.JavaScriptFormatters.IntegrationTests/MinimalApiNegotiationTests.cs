using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.IntegrationTests.Models;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public class MinimalApiNegotiationTests
{
    [Fact]
    public async Task EndpointWithoutMvcReturnsJsonByDefaultAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/single", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.Equal(
            /*lang=json,strict*/
            """
            {"city":"Anytown","state":"CA"}
            """,
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task FormatJsQueryReturnsJavaScriptLiteralAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join('\n', "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            body);
    }

    [Theory]
    [InlineData("true")]
    [InlineData("TRUE")]
    public async Task MinimizedTrueReturnsCompactLiteralAsync(string minimized)
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri($"api/single?format=js&minimized={minimized}", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal("const address = {city:\"Anytown\",state:\"CA\"};", body);
    }

    [Theory]
    [InlineData("false")]
    [InlineData("1")]
    public async Task MinimizedFalseOrInvalidKeepsIndentedLiteralAsync(string minimized)
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri($"api/single?format=js&minimized={minimized}", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join('\n', "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            body);
    }

    [Fact]
    public async Task MinimizedFalseOverridesCompactServerOptionsAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            formatterOptions: new JavaScriptOutputFormatterOptions { WriteCompacted = true }).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js&minimized=false", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join('\n', "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            body);
    }

    [Fact]
    public async Task QuotedTrueQuotesPropertyNamesAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js&quoted=true", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join('\n', "const address = {", "    \"city\": \"Anytown\",", "    \"state\": \"CA\"", "};"),
            body);
    }

    [Theory]
    [InlineData("name=hero", "const hero = {")]
    [InlineData("name=1invalid", "const address = {")]
    [InlineData("declaration=let", "let address = {")]
    [InlineData("declaration=VAR", "var address = {")]
    [InlineData("declaration=1", "const address = {")]
    [InlineData("declaration=bogus", "const address = {")]
    [InlineData("export=true", "export default {")]
    [InlineData("name=hero&declaration=let", "let hero = {")]
    public async Task NameDeclarationAndExportQueryKeysShapeTheDeclarationAsync(string query, string expectedStart)
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri($"api/single?format=js&{query}", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith(expectedStart, body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AcceptHeaderReturnsJavaScriptLiteralAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/single", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/javascript"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("text/javascript; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.StartsWith("const address = {", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task WildcardAcceptKeepsJsonAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/single", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GroupConventionNegotiatesEveryEndpointAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/group/address?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("const address = {", body, StringComparison.Ordinal);
        Assert.Contains("city: \"Otherwhere\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExplicitToJavaScriptEndpointNegotiatesAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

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
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/single", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("Accept", string.Join(',', response.Headers.Vary), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EndpointsReturningResultsAreLeftAloneAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/missing?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ApplicationJsonOptionsAreReusedAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            static options => options.SerializerOptions.PropertyNamingPolicy = null).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("City: \"Anytown\"", body, StringComparison.Ordinal);
        Assert.Contains("State: \"CA\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RegisteredSerializerWritesMinimalEndpointsAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            configureServices: static services => services.AddSingleton<IJavaScriptSerializer, StubJavaScriptSerializer>()).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(StubJavaScriptSerializer.Output, body);
    }

    [Fact]
    public async Task FormatterOptionsApplyToMinimalEndpointsAsync()
    {
        MinimalJavaScriptApi api = await MinimalJavaScriptApi.CreateAsync(
            formatterOptions: new JavaScriptOutputFormatterOptions { WriteCompacted = true, DeclarationKind = JavaScriptDeclarationKind.Let }).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/single?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("\n", body, StringComparison.Ordinal);
        Assert.Equal("let address = {city:\"Anytown\",state:\"CA\"};", body);
    }
}
