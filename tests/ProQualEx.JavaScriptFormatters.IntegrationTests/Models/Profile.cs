namespace ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

/// <summary>
/// A person profile used as test payload.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Age">The age.</param>
/// <param name="Address">The address.</param>
public sealed record Profile(string Name, int Age, Address Address);
