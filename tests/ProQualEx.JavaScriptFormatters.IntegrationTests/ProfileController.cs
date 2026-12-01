using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProQualEx.JavaScriptFormatters.IntegrationTests.Models;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

/// <summary>
/// Serves fixed payloads to exercise content negotiation.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api")]
public sealed class ProfileController : ControllerBase
{
    /// <summary>
    /// Returns a profile.
    /// </summary>
    /// <returns>The profile.</returns>
    [HttpGet("profile")]
    public ActionResult<Profile> GetProfile()
    {
        var result = new Profile("John Doe", 30, new Address("Anytown", "CA"));

        return Ok(result);
    }

    /// <summary>
    /// Returns an XML-serializable person.
    /// </summary>
    /// <returns>The person.</returns>
    [HttpGet("person")]
    public ActionResult<Person> GetPerson()
    {
        var result = new Person();

        return Ok(result);
    }

    /// <summary>
    /// Returns a scalar.
    /// </summary>
    /// <returns>The scalar.</returns>
    [HttpGet("scalar")]
    public ActionResult<int> GetScalar()
    {
        return Ok(42);
    }

    /// <summary>
    /// Returns an address book with a null note.
    /// </summary>
    /// <returns>The address book.</returns>
    [HttpGet("book")]
    public ActionResult<AddressBook> GetBook()
    {
        var result = new AddressBook("Ada", [new Address("Anytown", "CA"), new Address("Otherwhere", "NY")], Note: null);

        return Ok(result);
    }

    /// <summary>
    /// Returns a payload that must be escaped for script embedding.
    /// </summary>
    /// <returns>The payload.</returns>
    [HttpGet("html")]
    public ActionResult<HtmlPayload> GetHtml()
    {
        var result = new HtmlPayload("</script><script>alert(1)</script>");

        return Ok(result);
    }

    /// <summary>
    /// Returns a dictionary with a prototype-polluting key.
    /// </summary>
    /// <returns>The dictionary.</returns>
    [HttpGet("prototype")]
    public ActionResult<IReadOnlyDictionary<string, object?>> GetPrototype()
    {
        var result = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["__proto__"] = "polluted",
            ["name"] = "safe",
        };

        return Ok(result);
    }

    /// <summary>
    /// Returns a profile whose content type is pinned to JSON.
    /// </summary>
    /// <returns>The profile.</returns>
    [Produces("application/json")]
    [HttpGet("locked")]
    public ActionResult<Profile> GetLocked()
    {
        var result = new Profile("Jane Roe", 41, new Address("Otherwhere", "NY"));

        return Ok(result);
    }
}
