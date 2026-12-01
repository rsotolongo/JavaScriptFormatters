using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptBindingNameTests
{
    public static TheoryData<Type?, string> TypeNames => new()
    {
        { typeof(Profile), "profile" },
        { typeof(Address), "address" },
        { typeof(ReadingList<>), "readingList" },
        { typeof(Profile[]), "profile" },
        { typeof(Dictionary<string, Profile>), "dictionary" },
        { typeof(List<Profile>), "list" },
        { typeof(Function), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { typeof(int), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { typeof(int?), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { typeof(string), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { typeof(DateOnly), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { typeof(object), JavaScriptOutputFormatterOptions.FallbackBindingName },
        { null, JavaScriptOutputFormatterOptions.FallbackBindingName },
    };

    [Theory]
    [MemberData(nameof(TypeNames))]
    public void GetDerivesCamelCaseNameFromType(Type? objectType, string expected)
    {
        Assert.Equal(expected, JavaScriptBindingName.Get(objectType, bindingName: null));
    }

    [Fact]
    public void GetPrefersTheExplicitNameOverTheTypeName()
    {
        Assert.Equal("data", JavaScriptBindingName.Get(typeof(Profile), "data"));
    }

    [Fact]
    public void GetUsesTheExplicitNameForUnnamedResults()
    {
        Assert.Equal("data", JavaScriptBindingName.Get(typeof(int), "data"));
        Assert.Equal("data", JavaScriptBindingName.Get(new { Name = "x" }.GetType(), "data"));
    }

    [Fact]
    public void GetIgnoresAnExplicitNameThatIsNotAnIdentifier()
    {
        Assert.Equal(
            JavaScriptOutputFormatterOptions.FallbackBindingName,
            JavaScriptBindingName.Get(typeof(int), "1nvalid name"));
        Assert.Equal("profile", JavaScriptBindingName.Get(typeof(Profile), "1nvalid name"));
    }
}
