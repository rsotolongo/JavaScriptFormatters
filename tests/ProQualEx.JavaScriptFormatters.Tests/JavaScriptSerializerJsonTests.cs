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
    public void SerializeWithJsonAndVariableNameUsesTheName()
    {
        // lang=json
        const string json = """{"age":30}""";

        string result = JavaScriptSerializer.Serialize(json, "profile");

        Assert.Equal("const profile = {\n    age: 30\n};", result);
    }

    [Fact]
    public void SerializeWithJsonHonorsTheLiteralOptions()
    {
        JavaScriptOutputFormatterOptions options = new() { WriteIndented = false, VariableKind = JavaScriptVariableKind.Let };

        // lang=json
        const string json = """{"age":30}""";

        string result = JavaScriptSerializer.Serialize(json, "profile", options);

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
    public void SerializeWithJsonRejectsANullString()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(static () => JavaScriptSerializer.Serialize(null!));

        Assert.Equal("json", exception.ParamName);
    }

    [Fact]
    public void SerializeStillWritesAStringTypedAsObjectAsAStringValue()
    {
        object text = "hello";

        Assert.Equal("const value = \"hello\";", JavaScriptSerializer.Serialize(text));
    }
}
