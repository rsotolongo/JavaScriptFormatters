using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptSerializerJsonTests
{
    [Fact]
    public void SerializeParsesAJsonStringIntoAnObjectLiteral()
    {
        // lang=json
        const string json = """{"name":"John Doe","address":{"city":"Anytown"},"tags":["a","b"]}""";

        string result = JavaScriptSerializer.Serialize(json);

        Assert.Equal(
            string.Join(
                "\n",
                "const value = {",
                "    name: \"John Doe\",",
                "    address: {",
                "        city: \"Anytown\"",
                "    },",
                "    tags: [",
                "        \"a\",",
                "        \"b\"",
                "    ]",
                "};"),
            result);
    }

    [Fact]
    public void SerializeWithJsonAndBindingNameUsesTheName()
    {
        // lang=json
        const string json = """{"age":30}""";

        string result = JavaScriptSerializer.Serialize(json, new JavaScriptOutputFormatterOptions { BindingName = "profile" });

        Assert.Equal("const profile = {\n    age: 30\n};", result);
    }

    [Fact]
    public void SerializeWithJsonHonorsTheFormatterOptions()
    {
        JavaScriptOutputFormatterOptions options = new() { WriteCompacted = true, DeclarationKind = JavaScriptDeclarationKind.Let, BindingName = "profile" };

        // lang=json
        const string json = """{"age":30}""";

        string result = JavaScriptSerializer.Serialize(json, options);

        Assert.Equal("let profile = {age:30};", result);
    }

    [Theory]
    [InlineData("42", "const value = 42;")]
    [InlineData("null", "const value = null;")]
    [InlineData("\"text\"", "const value = \"text\";")]
    [InlineData("[]", "const value = [];")]
    public void SerializeWithJsonAcceptsAnyJsonRoot(string json, string expected)
    {
        Assert.Equal(expected, JavaScriptSerializer.Serialize(json));
    }

    [Fact]
    public void SerializeWithJsonRejectsInvalidJson()
    {
        Assert.ThrowsAny<JsonException>(static () => JavaScriptSerializer.Serialize("{not json"));
    }

    [Fact]
    public void SerializeStillWritesAStringTypedAsObjectAsAStringValue()
    {
        object text = "hello";

        Assert.Equal("const value = \"hello\";", JavaScriptSerializer.Serialize(text));
    }
}
