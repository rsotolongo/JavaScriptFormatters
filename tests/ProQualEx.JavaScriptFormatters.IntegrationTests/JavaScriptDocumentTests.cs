using System.Text.Encodings.Web;
using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public class JavaScriptDocumentTests
{
    public static TheoryData<JavaScriptVariableKind, string> VariableKinds => new()
    {
        { JavaScriptVariableKind.Const, "const" },
        { JavaScriptVariableKind.Let, "let" },
        { JavaScriptVariableKind.Var, "var" },
    };

    [Theory]
    [MemberData(nameof(VariableKinds))]
    public async Task VariableKindWritesTheChosenKeywordAsync(JavaScriptVariableKind kind, string keyword)
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(options => options.VariableKind = kind);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith($"{keyword} profile = {{", body, StringComparison.Ordinal);
        Assert.EndsWith("};", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportAsDefaultWritesAnEsModuleDefaultAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.ExportAsDefault = true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.StartsWith("export default {", body, StringComparison.Ordinal);
        Assert.DoesNotContain("const", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task QuotePropertyNamesQuotesEveryKeyAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.QuotePropertyNames = true);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("    \"name\": \"John Doe\",", body, StringComparison.Ordinal);
        Assert.Contains("        \"city\": \"Anytown\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CompactOutputIsWrittenOnOneLineAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.WriteIndented = false);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("\n", body, StringComparison.Ordinal);
        Assert.Equal(
            "const profile = {name:\"John Doe\",age:30,address:{city:\"Anytown\",state:\"CA\"}};",
            body);
    }

    [Fact]
    public async Task DefaultVariableNameNamesResultsWithoutAUsableTypeAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(static options => options.DefaultVariableName = "data");

        string body = await api.Client.GetStringAsync(
            new Uri("api/scalar?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal("const data = 42;", body);
    }

    [Fact]
    public async Task NestedCollectionsAndNullsAreWrittenAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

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
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        string body = await api.Client.GetStringAsync(
            new Uri("api/prototype?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("[\"__proto__\"]: \"polluted\"", body, StringComparison.Ordinal);
        Assert.Contains("name: \"safe\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("__proto__:", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ClosingScriptTagCannotEscapeTheScriptBlockAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync();

        string body = await api.Client.GetStringAsync(
            new Uri("api/html?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("</script>", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RelaxedJsonEncoderIsReusedAndStillCannotEscapeTheScriptBlockAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(
            configureJson: static options => options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping);

        string body = await api.Client.GetStringAsync(
            new Uri("api/html?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.DoesNotContain("</script>", body, StringComparison.Ordinal);
        Assert.Contains("<\\/script>", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExistingJsonSerializerOptionsAreReusedForPropertyNamingAsync()
    {
        await using JavaScriptApi api = await JavaScriptApi.CreateAsync(
            configureJson: static options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

        string body = await api.Client.GetStringAsync(
            new Uri("api/profile?format=js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("    Name: \"John Doe\",", body, StringComparison.Ordinal);
    }
}
