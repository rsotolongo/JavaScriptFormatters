namespace ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

/// <summary>
/// A postal address used as test payload.
/// </summary>
/// <param name="City">The city.</param>
/// <param name="State">The state.</param>
public sealed record Address(string City, string State);
