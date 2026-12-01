namespace ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

/// <summary>
/// A payload carrying markup, used to test script-safe escaping.
/// </summary>
/// <param name="Value">The markup.</param>
public sealed record HtmlPayload(string Value);
