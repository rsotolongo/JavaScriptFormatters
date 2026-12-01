using System.Runtime.CompilerServices;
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
    public void SerializeDerivesBindingNameFromDeclaredType()
    {
        Address address = new("Anytown", "CA");

        Assert.Equal(
            string.Join("\n", "const address = {", "    city: \"Anytown\",", "    state: \"CA\"", "};"),
            JavaScriptSerializer.Serialize(address, serializerOptions: WebOptions, declaredType: typeof(Address)));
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
        Assert.Equal("const value = 42;", JavaScriptSerializer.Serialize(42, serializerOptions: WebOptions, declaredType: typeof(int)));
        Assert.Equal("const value = null;", JavaScriptSerializer.Serialize(value: null, serializerOptions: WebOptions, declaredType: typeof(object)));
    }

    [Fact]
    public void SerializeUsesTheConfiguredBindingNameForUnnamedTypes()
    {
        JavaScriptOutputFormatterOptions options = new() { BindingName = "data" };

        Assert.Equal("const data = 42;", JavaScriptSerializer.Serialize(42, options, WebOptions, typeof(int)));
    }

    [Fact]
    public void SerializeUsesTheConfiguredBindingNameOverTheTypeDerivedOne()
    {
        Address address = new("Anytown", "CA");

        string result = JavaScriptSerializer.Serialize(address, formatterOptions: new JavaScriptOutputFormatterOptions { BindingName = "profile" }, serializerOptions: WebOptions);

        Assert.StartsWith("const profile = {", result, StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeIgnoresAnUnusableConfiguredBindingName()
    {
        Address address = new("Anytown", "CA");
        JavaScriptOutputFormatterOptions options = new() { BindingName = "1nvalid name" };

        Assert.StartsWith("const address = {", JavaScriptSerializer.Serialize(address, formatterOptions: options, serializerOptions: WebOptions), StringComparison.Ordinal);
        Assert.Equal("const value = 42;", JavaScriptSerializer.Serialize(42, formatterOptions: options, serializerOptions: WebOptions));
    }

    [Fact]
    public void SerializeHonoursDeclarationAndModuleOptions()
    {
        Address address = new("Anytown", "CA");

        Assert.StartsWith(
            "var address = {",
            JavaScriptSerializer.Serialize(address, new JavaScriptOutputFormatterOptions { DeclarationKind = JavaScriptDeclarationKind.Var }, WebOptions, typeof(Address)),
            StringComparison.Ordinal);
        Assert.StartsWith(
            "export default {",
            JavaScriptSerializer.Serialize(address, new JavaScriptOutputFormatterOptions { ExportAsDefault = true }, WebOptions, typeof(Address)),
            StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeCompactStaysOnOneLine()
    {
        Address address = new("Anytown", "CA");

        Assert.Equal(
            "const address = {city:\"Anytown\",state:\"CA\"};",
            JavaScriptSerializer.Serialize(address, new JavaScriptOutputFormatterOptions { WriteCompacted = true }, WebOptions, typeof(Address)));
    }
}
