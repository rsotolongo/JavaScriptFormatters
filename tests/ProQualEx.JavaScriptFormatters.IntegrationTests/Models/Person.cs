namespace ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

// XmlSerializer needs a default constructor and settable properties, which records do not have.

/// <summary>
/// A mutable person used to test XML serialization.
/// </summary>
public sealed class Person
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; } = "John Doe";

    /// <summary>
    /// Gets or sets the age.
    /// </summary>
    public int Age { get; set; } = 30;
}
