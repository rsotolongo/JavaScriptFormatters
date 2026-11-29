using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Tests.TestData;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptVariableNameTests
{
    public static TheoryData<Type?, string> TypeNames => new()
    {
        { typeof(Profile), "profile" },
        { typeof(Address), "address" },
        { typeof(ReadingList<>), "readingList" },
        { typeof(Profile[]), "profile" },
        { typeof(Dictionary<string, Profile>), "dictionary" },
        { typeof(List<Profile>), "list" },
        { typeof(Function), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { typeof(int), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { typeof(int?), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { typeof(string), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { typeof(DateOnly), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { typeof(object), JavaScriptOutputFormatterOptions.FallbackVariableName },
        { null, JavaScriptOutputFormatterOptions.FallbackVariableName },
    };

    [Theory]
    [MemberData(nameof(TypeNames))]
    public void GetDerivesCamelCaseNameFromType(Type? objectType, string expected)
    {
        Assert.Equal(expected, JavaScriptVariableName.Get(objectType, JavaScriptOutputFormatterOptions.FallbackVariableName));
    }

    [Fact]
    public void GetPrefersTypeNameOverDefaultName()
    {
        Assert.Equal("profile", JavaScriptVariableName.Get(typeof(Profile), "data"));
    }

    [Fact]
    public void GetUsesDefaultNameForUnnamedResults()
    {
        Assert.Equal("data", JavaScriptVariableName.Get(typeof(int), "data"));
        Assert.Equal("data", JavaScriptVariableName.Get(new { Name = "x" }.GetType(), "data"));
    }

    [Fact]
    public void GetFallsBackWhenDefaultNameIsNotAnIdentifier()
    {
        Assert.Equal(
            JavaScriptOutputFormatterOptions.FallbackVariableName,
            JavaScriptVariableName.Get(typeof(int), "1nvalid name"));
    }
}
