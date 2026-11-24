using Microsoft.AspNetCore.Mvc;

namespace ProQualEx.JavaScriptFormatters.IntegrationTests;

[ApiController]
[Route("api")]
public sealed class ProfileController : ControllerBase
{
    [HttpGet("profile")]
    public Profile GetProfile()
    {
        return new Profile("John Doe", 30, new Address("Anytown", "CA"));
    }

    [HttpGet("person")]
    public Person GetPerson()
    {
        return new Person();
    }

    [HttpGet("scalar")]
    public int GetScalar()
    {
        return 42;
    }

    [HttpGet("book")]
    public AddressBook GetBook()
    {
        return new AddressBook("Ada", [new Address("Anytown", "CA"), new Address("Otherwhere", "NY")], Note: null);
    }

    [HttpGet("html")]
    public HtmlPayload GetHtml()
    {
        return new HtmlPayload("</script><script>alert(1)</script>");
    }

    [HttpGet("prototype")]
    public IReadOnlyDictionary<string, object?> GetPrototype()
    {
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["__proto__"] = "polluted",
            ["name"] = "safe",
        };
    }

    [Produces("application/json")]
    [HttpGet("locked")]
    public Profile GetLocked()
    {
        return new Profile("John Doe", 30, new Address("Anytown", "CA"));
    }
}
