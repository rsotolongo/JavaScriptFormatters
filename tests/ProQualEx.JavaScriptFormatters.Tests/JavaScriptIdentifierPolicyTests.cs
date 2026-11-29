using ProQualEx.JavaScriptFormatters.Core;
using Xunit;

namespace ProQualEx.JavaScriptFormatters.Tests;

public class JavaScriptIdentifierPolicyTests
{
    [Theory]
    [InlineData("name")]
    [InlineData("Name")]
    [InlineData("_private")]
    [InlineData("$amount")]
    [InlineData("a1")]
    [InlineData("camelCase")]
    [InlineData("__proto__")]
    public void IsIdentifierReturnsTrueForJavaScriptIdentifiers(string name)
    {
        Assert.True(JavaScriptIdentifierPolicy.IsIdentifier(name));
    }

    [Theory]
    [InlineData("")]
    [InlineData("2fast")]
    [InlineData("my-key")]
    [InlineData("with space")]
    [InlineData("dot.name")]
    [InlineData("café")]
    [InlineData("default")]
    [InlineData("class")]
    [InlineData("yield")]
    public void IsIdentifierReturnsFalseForNamesThatNeedQuoting(string name)
    {
        Assert.False(JavaScriptIdentifierPolicy.IsIdentifier(name));
    }

    [Theory]
    [InlineData("__proto__")]
    [InlineData("constructor")]
    [InlineData("prototype")]
    public void IsPrototypePollutingReturnsTrueForSpecialLiteralKeys(string name)
    {
        Assert.True(JavaScriptIdentifierPolicy.IsPrototypePolluting(name));
    }

    [Theory]
    [InlineData("name")]
    [InlineData("proto")]
    [InlineData("_proto_")]
    public void IsPrototypePollutingReturnsFalseForOrdinaryKeys(string name)
    {
        Assert.False(JavaScriptIdentifierPolicy.IsPrototypePolluting(name));
    }
}
