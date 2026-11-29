using System.Text.Encodings.Web;
using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptObjectWriterTests
{
    private static readonly JsonSerializerOptions RelaxedJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    [Fact]
    public void WriteProfileReturnsIndentedObjectLiteral()
    {
        Profile profile = new("John Doe", 30, new Address("Anytown", "CA"));
        string expected = JavaScriptWriterHarness.Lines(
            "const profile = {",
            "    name: \"John Doe\",",
            "    age: 30,",
            "    address: {",
            "        city: \"Anytown\",",
            "        state: \"CA\"",
            "    }",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(profile, declaration: "const profile = "));
    }

    [Fact]
    public void WriteCompactOutputOmitsLineBreaks()
    {
        JavaScriptOutputFormatterOptions options = new() { WriteIndented = false };
        Profile profile = new("John Doe", 30, new Address("Anytown", "CA"));

        Assert.Equal(
            "const profile = {name:\"John Doe\",age:30,address:{city:\"Anytown\",state:\"CA\"}};",
            JavaScriptWriterHarness.Write(profile, options, declaration: "const profile = "));
    }

    [Fact]
    public void WriteNestedCollectionsPreserveOrder()
    {
        var value = new { Rows = new[] { new[] { 1, 2 }, [] } };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    rows: [",
            "        [",
            "            1,",
            "            2",
            "        ],",
            "        []",
            "    ]",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value));
    }

    [Fact]
    public void WriteEmptyObjectAndEmptyArrayStayOnOneLine()
    {
        var value = new { Items = new { }, Rows = Array.Empty<string>() };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    items: {},",
            "    rows: []",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value));
    }

    [Fact]
    public void WriteNullRootValueWritesNullLiteral()
    {
        Assert.Equal("const value = null;", JavaScriptWriterHarness.Write(value: null));
    }

    [Fact]
    public void WriteNullPropertyKeepsTheKeyAndWritesNull()
    {
        const string? nickname = "Bob";
        const string? secret = null;
        var value = new { Nickname = nickname, Secret = secret };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    nickname: \"Bob\",",
            "    secret: null",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value));
    }

    [Fact]
    public void WriteBooleansWriteJavaScriptLiterals()
    {
        var value = new { Active = true, Deleted = false };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    active: true,",
            "    deleted: false",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value));
    }

    [Fact]
    public void WriteNumbersKeepTheDigitsTheSerializerProduced()
    {
        var value = new { Count = 42, Ratio = 0.5, Price = 19.99m, Negative = -7 };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    count: 42,",
            "    ratio: 0.5,",
            "    price: 19.99,",
            "    negative: -7",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value));
    }

    [Fact]
    public void WriteDictionariesNestAsObjects()
    {
        Dictionary<string, object?> values = new(StringComparer.Ordinal)
        {
            ["count"] = 1,
            ["nested"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["ok"] = true },
        };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            "    count: 1,",
            "    nested: {",
            "        ok: true",
            "    }",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(values));
    }

    [Fact]
    public void WriteQuotesBackslashesAndNewlinesAreEscaped()
    {
        var value = new { Text = "He said \"hi\" and C:\\path\nnext" };
        string expected = JavaScriptWriterHarness.Lines(
            "const value = {",
            @"    text: ""He said \""hi\"" and C:\\path\nnext""",
            "};");

        Assert.Equal(expected, JavaScriptWriterHarness.Write(value, serializerOptions: RelaxedJsonOptions));
    }

    [Fact]
    public void WriteReusesTheEncoderOfTheConfiguredJsonOptions()
    {
        var value = new { Text = "say \"hi\"" };

        string result = JavaScriptWriterHarness.Write(value, serializerOptions: JavaScriptWriterHarness.WebJsonOptions);

        // The default JavaScriptEncoder escapes the quote as \u0022 instead of \".
        Assert.Contains(@"text: ""say \u0022hi\u0022""", result, StringComparison.Ordinal);
    }

    [Fact]
    public void WriteClosingScriptTagCannotBreakOutOfAScriptBlock()
    {
        var value = new { Html = "</script><script>alert(1)</script>" };

        string result = JavaScriptWriterHarness.Write(value, serializerOptions: RelaxedJsonOptions);

        Assert.DoesNotContain("</script>", result, StringComparison.Ordinal);
        Assert.Contains("<\\/script>", result, StringComparison.Ordinal);
    }

    [Fact]
    public void WriteLineAndParagraphSeparatorsAreEscaped()
    {
        var value = new { Text = $"a{char.ConvertFromUtf32(0x2028)}b{char.ConvertFromUtf32(0x2029)}c" };

        string result = JavaScriptWriterHarness.Write(value, serializerOptions: RelaxedJsonOptions);

        Assert.DoesNotContain(char.ConvertFromUtf32(0x2028), result, StringComparison.Ordinal);
        Assert.DoesNotContain(char.ConvertFromUtf32(0x2029), result, StringComparison.Ordinal);
        Assert.Contains(@"text: ""a\u2028b\u2029c""", result, StringComparison.Ordinal);
    }
}
