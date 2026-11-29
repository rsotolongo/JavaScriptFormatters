using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptIdentifierTests
{
    [Theory]
    [InlineData("name")]
    [InlineData("_private")]
    [InlineData("$amount")]
    [InlineData("a1")]
    [InlineData("camelCase")]
    public void WriteKeyThatIsAnIdentifierWithoutQuotes(string key)
    {
        string result = JavaScriptWriterHarness.Write(NewPayload(key));

        Assert.Contains($"{key}: 1", result, StringComparison.Ordinal);
        Assert.DoesNotContain($"\"{key}\"", result, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("default")]
    [InlineData("class")]
    [InlineData("function")]
    [InlineData("new")]
    [InlineData("typeof")]
    public void WriteReservedWordKeyWithQuotes(string key)
    {
        string result = JavaScriptWriterHarness.Write(NewPayload(key));

        Assert.Contains($"\"{key}\": 1", result, StringComparison.Ordinal);
        Assert.DoesNotContain($"{key}: 1", result, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("my-key")]
    [InlineData("2fast")]
    [InlineData("with space")]
    [InlineData("dot.name")]
    [InlineData("café")]
    [InlineData("")]
    public void WriteKeyThatIsNotAnIdentifierWithQuotes(string key)
    {
        string result = JavaScriptWriterHarness.Write(NewPayload(key));

        Assert.Contains($"{JsonSerializer.Serialize(key)}: 1", result, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("__proto__")]
    [InlineData("constructor")]
    [InlineData("prototype")]
    public void WritePrototypePollutingKeyAsComputedProperty(string key)
    {
        string result = JavaScriptWriterHarness.Write(NewPayload(key));

        Assert.Contains($"[\"{key}\"]: 1", result, StringComparison.Ordinal);
        Assert.DoesNotContain($"{key}: 1", result, StringComparison.Ordinal);
    }

    [Fact]
    public void WriteQuotePropertyNamesOptionQuotesIdentifierKeys()
    {
        JavaScriptOutputFormatterOptions options = new() { QuotePropertyNames = true };

        string result = JavaScriptWriterHarness.Write(NewPayload("name"), options);

        Assert.Contains("\"name\": 1", result, StringComparison.Ordinal);
    }

    // Keys are compared ordinally, which is also what makes "café" and "2fast" stay quoted.
    private static Dictionary<string, object?> NewPayload(string key)
    {
        return new Dictionary<string, object?>(StringComparer.Ordinal) { [key] = 1 };
    }
}
