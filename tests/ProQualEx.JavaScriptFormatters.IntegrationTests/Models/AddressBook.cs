namespace ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

/// <summary>
/// An owner with addresses, used as test payload.
/// </summary>
/// <param name="Owner">The owner.</param>
/// <param name="Addresses">The addresses.</param>
/// <param name="Note">An optional note.</param>
public sealed record AddressBook(string Owner, IReadOnlyList<Address> Addresses, string? Note);
