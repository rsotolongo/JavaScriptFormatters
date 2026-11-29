using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public class ContentNegotiationTests
{
    [Fact]
    public async Task AcceptTextJavascriptReturnsJavaScriptLiteralAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/profile", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/javascript"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/javascript; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.Equal(ProfileDocument(), await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task RegisteredSerializerWritesControllerResultsAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(
            configureServices: static services => services.AddSingleton<IJavaScriptSerializer, StubJavaScriptSerializer>());

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(StubJavaScriptSerializer.Output, body);
    }

    [Fact]
    public async Task FormatJsQueryReturnsJavaScriptLiteralAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(ProfileDocument(), body);
    }

    [Fact]
    public async Task AcceptApplicationJavascriptReturnsJavaScriptLiteralAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/profile", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/javascript"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.StartsWith("const profile = {", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task NoAcceptHeaderKeepsJsonAsTheDefaultAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/profile", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.Equal(
            // lang=json
            """
            {"name":"John Doe","age":30,"address":{"city":"Anytown","state":"CA"}}
            """,
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task WildcardAcceptKeepsJsonAsTheDefaultAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/profile", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AcceptJsonStillReturnsJsonAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/profile", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
        Assert.StartsWith("{\"", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ResponseAdvertisesVaryAcceptAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/profile", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/javascript"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Contains("Accept", string.Join(',', response.Headers.Vary), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task FormatJsonQueryStillReturnsJsonAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/profile?format=json", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AcceptXmlStillReturnsXmlAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("api/person", UriKind.Relative));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

        using HttpResponseMessage response = await api.Client.SendAsync(request, TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.StartsWith("application/xml", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
        Assert.Contains("<Name>John Doe</Name>", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnknownFormatQueryKeepsTheJsonBehaviorUnchangedAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/profile?format=csv", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExplicitProducesAttributeWinsOverFormatQueryAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        using HttpResponseMessage response = await api.Client.GetAsync(
            new Uri("api/locked?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith("application/json", response.Content.Headers.ContentType?.ToString(), StringComparison.Ordinal);
    }

    private static string ProfileDocument()
    {
        return string.Join(
            '\n',
            "const profile = {",
            "    name: \"John Doe\",",
            "    age: 30,",
            "    address: {",
            "        city: \"Anytown\",",
            "        state: \"CA\"",
            "    }",
            "};");
    }
}
