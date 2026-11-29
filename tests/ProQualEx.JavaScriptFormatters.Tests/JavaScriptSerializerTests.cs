using System.Text;
using System.Text.Json;
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptSerializerTests
{
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    [Fact]
    public void SerializeDerivesVariableNameFromDeclaredType()
    {
        Address address = new("Anytown", "CA");

        Assert.Equal(
            string.Join("\n", "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            JavaScriptSerializer.Serialize(address, typeof(Address), serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeUsesRuntimeTypeWhenNoTypeIsGiven()
    {
        object value = new Address("Anytown", "CA");

        Assert.Contains("const address = {", JavaScriptSerializer.Serialize(value, serializerOptions: WebOptions), StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeFallsBackForTypesWithoutAUsableName()
    {
        Assert.Equal("const value = 42;", JavaScriptSerializer.Serialize(42, typeof(int), serializerOptions: WebOptions));
        Assert.Equal("const value = null;", JavaScriptSerializer.Serialize(value: null, typeof(object), serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeUsesTheConfiguredDefaultVariableName()
    {
        JavaScriptOutputFormatterOptions options = new() { DefaultVariableName = "data" };

        Assert.Equal("const data = 42;", JavaScriptSerializer.Serialize(42, typeof(int), options, WebOptions));
    }

    [Fact]
    public void SerializeWithExplicitVariableNameOverridesTheTypeDerivedOne()
    {
        Address address = new("Anytown", "CA");

        string result = JavaScriptSerializer.Serialize(address, "profile", serializerOptions: WebOptions);

        Assert.StartsWith("const profile = {", result, StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeWithUnusableExplicitVariableNameFallsBack()
    {
        Address address = new("Anytown", "CA");

        Assert.StartsWith(
            "const value = {",
            JavaScriptSerializer.Serialize(address, "1nvalid name", serializerOptions: WebOptions),
            StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeHonoursDeclarationAndModuleOptions()
    {
        Address address = new("Anytown", "CA");

        Assert.StartsWith(
            "var address = {",
            JavaScriptSerializer.Serialize(address, typeof(Address), new JavaScriptOutputFormatterOptions { VariableKind = JavaScriptVariableKind.Var }, WebOptions),
            StringComparison.Ordinal);
        Assert.StartsWith(
            "export default {",
            JavaScriptSerializer.Serialize(address, typeof(Address), new JavaScriptOutputFormatterOptions { ExportAsDefault = true }, WebOptions),
            StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeCompactStaysOnOneLine()
    {
        Address address = new("Anytown", "CA");

        Assert.Equal(
            "const address = {city:\"Anytown\",state:\"CA\"};",
            JavaScriptSerializer.Serialize(address, typeof(Address), new JavaScriptOutputFormatterOptions { WriteIndented = false }, WebOptions));
    }

    [Fact]
    public void SerializeToUtf8BytesMatchesTheStringOverload()
    {
        Profile profile = new("John Doe", 30, new Address("Anytown", "CA"));

        byte[] bytes = JavaScriptSerializer.SerializeToUtf8Bytes(profile, serializerOptions: WebOptions);

        Assert.Equal(JavaScriptSerializer.Serialize(profile, serializerOptions: WebOptions), Encoding.UTF8.GetString(bytes));
        Assert.True(bytes.Length > 0);

        // A UTF-8 byte order mark would corrupt the file a script tag loads.
        Assert.NotEqual<byte>(0xEF, bytes[0]);
    }

    [Fact]
    public async Task SerializeToStreamWritesTheSameBytesAsync()
    {
        Profile profile = new("John Doe", 30, new Address("Anytown", "CA"));
        await using MemoryStream output = new();

        await JavaScriptSerializer.SerializeToStreamAsync(
            output, profile, serializerOptions: WebOptions, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(JavaScriptSerializer.SerializeToUtf8Bytes(profile, serializerOptions: WebOptions), output.ToArray());
    }

    [Fact]
    public async Task SerializeToStreamRejectsANullStreamAsync()
    {
        Stream? missing = null;

        ArgumentNullException exception = await Assert.ThrowsAsync<ArgumentNullException>(
            () => JavaScriptSerializer.SerializeToStreamAsync(
                missing!, new Address("Anytown", "CA"), cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("output", exception.ParamName);
    }
}
