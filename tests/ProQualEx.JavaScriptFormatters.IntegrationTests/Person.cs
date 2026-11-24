namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

// XmlSerializer needs a default constructor and settable properties, which records do not have.
public sealed class Person
{
    public string Name { get; set; } = "John Doe";

    public int Age { get; set; } = 30;
}
