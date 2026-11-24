namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

public sealed record AddressBook(string Owner, IReadOnlyList<Address> Addresses, string? Note);
