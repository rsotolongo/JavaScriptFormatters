using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.IntegrationTests.Models;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public class JavaScriptDocumentTests
{
    public static TheoryData<JavaScriptDeclarationKind, string> DeclarationKinds => new()
    {
        { JavaScriptDeclarationKind.Const, "const" },
        { JavaScriptDeclarationKind.Let, "let" },
        { JavaScriptDeclarationKind.Var, "var" },
    };

    [Theory]
    [MemberData(nameof(DeclarationKinds))]
    public async Task DeclarationKindWritesTheChosenKeywordAsync(JavaScriptDeclarationKind kind, string keyword)
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(options => options.DeclarationKind = kind).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith($"{keyword} profile = {{", body, StringComparison.Ordinal);
        Assert.EndsWith("};", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportAsDefaultWritesAnEsModuleDefaultAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.ExportAsDefault = true).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith("export default {", body, StringComparison.Ordinal);
        Assert.DoesNotContain("const", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task QuotePropertyNamesQuotesEveryKeyAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.QuotePropertyNames = true).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("    \"name\": \"John Doe\",", body, StringComparison.Ordinal);
        Assert.Contains("        \"city\": \"Anytown\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CompactOutputIsWrittenOnOneLineAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.WriteCompacted = true).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("\n", body, StringComparison.Ordinal);
        Assert.Equal(
            "const profile = {name:\"John Doe\",age:30,address:{city:\"Anytown\",state:\"CA\"}};",
            body);
    }

    [Fact]
    public async Task BindingNameNamesTheResultAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.BindingName = "data").ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/scalar?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal("const data = 42;", body);
    }

    [Fact]
    public async Task NestedCollectionsAndNullsAreWrittenAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/book?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(
            string.Join(
                '\n',
                "const addressBook = {",
                "    owner: \"Ada\",",
                "    addresses: [",
                "        {",
                "            city: \"Anytown\",",
                "            state: \"CA\"",
                "        },",
                "        {",
                "            city: \"Otherwhere\",",
                "            state: \"NY\"",
                "        }",
                "    ],",
                "    note: null",
                "};"),
            body);
    }

    [Fact]
    public async Task PrototypePollutingKeyIsWrittenAsAComputedPropertyAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/prototype?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("[\"__proto__\"]: \"polluted\"", body, StringComparison.Ordinal);
        Assert.Contains("name: \"safe\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("__proto__:", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ClosingScriptTagCannotEscapeTheScriptBlockAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/html?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("</script>", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RelaxedJsonEncoderIsReusedAndStillCannotEscapeTheScriptBlockAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(
            configureJson: static options => options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/html?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("</script>", body, StringComparison.Ordinal);
        Assert.Contains("<\\/script>", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExistingJsonSerializerOptionsAreReusedForPropertyNamingAsync()
    {
        JavaScriptApi api = await JavaScriptApi.CreateAsync(
            configureJson: static options => options.JsonSerializerOptions.PropertyNamingPolicy = null).ConfigureAwait(true);
        await using ConfiguredAsyncDisposable _ = api.ConfigureAwait(true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("    Name: \"John Doe\",", body, StringComparison.Ordinal);
    }
}
