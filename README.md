# ProQualEx.JavaScriptFormatters

Write any .NET value as a **JavaScript object literal**, from a console application, a job or an
ASP.NET Core MVC controller or Minimal API endpoint. The web integrations serve JSON by default and
return JavaScript when the client requests it.

```javascript
const profile = {
    name: "John Doe",
    age: 30,
    address: {
        city: "Anytown",
        state: "CA"
    }
};
```

- Targets `net11.0`. Two packages, so a console application never takes an ASP.NET Core dependency:

  | Package | Contents | Dependencies |
  |---|---|---|
  | `ProQualEx.JavaScriptFormatters.Core` | `JavaScriptSerializer`, the `IJavaScriptSerializer` contract, its DI registration and the literal options | none |
  | `ProQualEx.JavaScriptFormatters.Web` | MVC formatter, Minimal API negotiation | the core package and the `Microsoft.AspNetCore.App` framework reference |

- Serializes with `System.Text.Json`, **reusing the application's configured `JsonSerializerOptions`**
  (naming policy, converters, encoders, ignore rules all apply).
- No regular expressions over the payload: the value is serialized to JSON, parsed with `JsonDocument`,
  then re-emitted token by token.

## Installation

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Core  # console apps, jobs, libraries
dotnet add package ProQualEx.JavaScriptFormatters.Web   # ASP.NET Core; includes the package above
```

Import `ProQualEx.JavaScriptFormatters.Core` for the serializer and options, and
`ProQualEx.JavaScriptFormatters.Web` for the registration methods and Minimal API extensions.

## Console application guide

A console application needs only the core package. It has no package dependencies and no ASP.NET Core.

```sh
dotnet new console -n ProfileExporter
cd ProfileExporter
dotnet add package ProQualEx.JavaScriptFormatters.Core
```

### 1. Serialize JSON text

A `string` passed to `JavaScriptSerializer.Serialize` is parsed as JSON. The second argument names the variable.

```csharp
using ProQualEx.JavaScriptFormatters.Core;

var json = """{"name":"John Doe","age":30,"address":{"city":"Anytown"}}""";

Console.WriteLine(JavaScriptSerializer.Serialize(json, "profile"));
```

```javascript
const profile = {
    name: "John Doe",
    age: 30,
    address: {
        city: "Anytown"
    }
};
```

Without a name the variable is called `value`. Invalid JSON throws a `JsonException`, and a `null` string
throws `ArgumentNullException`:

```csharp
try
{
    JavaScriptSerializer.Serialize("{not json", "profile");
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"Invalid JSON: {exception.Message}");
}
```

### 2. Serialize .NET objects

Any object works. The variable name is derived from the type when it lives in a namespace
(`MyApp.Profile` becomes `profile`) and falls back to `value` for primitives, framework types, anonymous types and
types in the global namespace, such as a record declared in top-level statements. Pass a name to avoid depending on that.

```csharp
var script = JavaScriptSerializer.Serialize(new Profile("John Doe", 30), "hero");   // const hero = { ... };

public sealed record Profile(string Name, int Age);
```

To write a `string` as a string value instead of parsing it, pass it as an `object`:
`JavaScriptSerializer.Serialize((object)text)`.

### 3. Choose the output shape

```csharp
var options = new JavaScriptOutputFormatterOptions
{
    WriteIndented = false,                 // one line instead of 4-space indentation
    VariableKind = JavaScriptVariableKind.Let,
    // QuotePropertyNames = true,          // always quote keys
    // ExportAsDefault = true,             // export default { ... };
    // DefaultVariableName = "data",       // used when no name can be derived
};

Console.WriteLine(JavaScriptSerializer.Serialize(json, "profile", options));
// let profile = {name:"John Doe",age:30,address:{city:"Anytown"}};
```

`JavaScriptOutputFormatterOptions` is described in [Configuration](#configuration).

### 4. Write a file, a stream or bytes

```csharp
await File.WriteAllTextAsync("profile.js", JavaScriptSerializer.Serialize(json, "profile"));

await using var stream = File.Create("profile.js");
await JavaScriptSerializer.SerializeToStreamAsync(stream, new Profile("John Doe", 30), options);

byte[] utf8 = JavaScriptSerializer.SerializeToUtf8Bytes(new Profile("John Doe", 30));
```

The output is UTF-8 without a byte order mark and always ends with a semicolon.

### 5. Use dependency injection

Register the serializer and depend on `IJavaScriptSerializer`, so tests can substitute it. The interface exposes
the same methods as the static class, and `JavaScriptSerializerService` implements it by calling them.
`AddJavaScriptSerializer()` registers a singleton unless a serializer is already registered.

`IServiceCollection` comes from `Microsoft.Extensions.DependencyInjection.Abstractions`, which ships with .NET 11,
so the core package keeps no package dependencies. To build a container yourself, add the implementation package,
or use the generic host.

```sh
dotnet add package Microsoft.Extensions.DependencyInjection
```

```csharp
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.JavaScriptFormatters.Core;

var provider = new ServiceCollection()
    .AddJavaScriptSerializer()
    .AddSingleton<ProfileExporter>()
    .BuildServiceProvider();

Console.WriteLine(provider.GetRequiredService<ProfileExporter>().Export(new Profile("Jane Doe", 28)));

public sealed record Profile(string Name, int Age);

public sealed class ProfileExporter(IJavaScriptSerializer serializer)
{
    public string Export(Profile profile) => serializer.Serialize(profile, "profile");
}
```

With the generic host, call `builder.Services.AddJavaScriptSerializer()` on `Host.CreateApplicationBuilder(args)`
and take `IJavaScriptSerializer` in a constructor.

## Web application guide

An ASP.NET Core application needs the web package, which brings the core package with it. Endpoints keep
serving JSON by default and return JavaScript when the client asks for it.

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Web
```

### 1. MVC controllers

```csharp
// Program.cs
using ProQualEx.JavaScriptFormatters.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJavaScriptFormatters();

var app = builder.Build();
app.MapControllers();
app.Run();
```

```csharp
// ProfileController.cs
using Microsoft.AspNetCore.Mvc;

namespace MyApp;

[ApiController]
[Route("api")]
public sealed class ProfileController : ControllerBase
{
    [HttpGet("profile")]
    public Profile GetProfile() => new("John Doe", 30);
}

public sealed record Profile(string Name, int Age);
```

| Request | Response |
|---|---|
| `GET /api/profile` | `application/json` |
| `GET /api/profile?format=js` | `text/javascript`: `const profile = { ... };` |
| `GET /api/profile` with `Accept: text/javascript` | same JavaScript |

`AddJavaScriptFormatters()` also registers `IJavaScriptSerializer`. See [MVC content negotiation](#mvc-content-negotiation)
for the full table.

### 2. Minimal APIs

Register the serializer yourself, because there is no MVC builder to do it, and add
`.WithJavaScriptNegotiation()` to an endpoint or group. Use `.ToJavaScript()` to opt in on one returned value.

```csharp
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddJavaScriptSerializer();

var app = builder.Build();

var api = app.MapGroup("/api").WithJavaScriptNegotiation();
api.MapGet("/profile", () => new Profile("John Doe", 30));
app.MapGet("/featured", () => new Profile("Jane Doe", 28).ToJavaScript());

app.Run();

public sealed record Profile(string Name, int Age);
```

A Minimal API without `AddJavaScriptSerializer()` fails when a JavaScript response is requested, because the
result resolves `IJavaScriptSerializer` from the container.

### 3. Customize the output

MVC options are set once in `AddJavaScriptFormatters`. Minimal APIs take them per endpoint, group or value;
MVC options do not apply to them.

```csharp
using ProQualEx.JavaScriptFormatters.Core;

builder.Services
    .AddControllers()
    .AddJavaScriptFormatters(options =>
    {
        options.WriteIndented = false;
        options.VariableKind = JavaScriptVariableKind.Let;
    });

var literal = new JavaScriptOutputFormatterOptions { WriteIndented = false };

app.MapGroup("/api").WithJavaScriptNegotiation(literal);
app.MapGet("/featured", () => new Profile("Jane Doe", 28).ToJavaScript(literal));
```

Property names follow the application's JSON options (`AddJsonOptions` for MVC, `ConfigureHttpJsonOptions` for
Minimal APIs), so a naming policy or converter applies to the JavaScript output too.

To replace the serializer, register your own `IJavaScriptSerializer` before the defaults are added:

```csharp
builder.Services.AddSingleton<IJavaScriptSerializer, MyJavaScriptSerializer>();
builder.Services.AddControllers().AddJavaScriptFormatters();
```

### 4. Load the data from a page

A `<script>` tag sends `Accept: */*`, so select the format with the query string. The declared variable is then
available to the page's scripts.

```html
<script src="/api/profile?format=js"></script>
<script>
  console.log(profile.name);
</script>
```

Use the `application/json` default for `fetch` calls, and `?format=js` for script tags. Add
`SetVaryByQuery("format")` and `SetVaryByHeader("Accept")` to server-side cache policies, as described in
[Caching and proxies](#caching-and-proxies).

## MVC controllers

```csharp
using ProQualEx.JavaScriptFormatters.Web;

builder.Services
    .AddControllers()
    .AddXmlSerializerFormatters()
    .AddJavaScriptFormatters();
```

`AddJavaScriptFormatters()` appends the formatter after the existing ones and registers the `js` format
mapping. No controller attribute, no `Accept` header check and no format-specific code inside actions is
needed — the same action serves every format:

```csharp
[ApiController]
[Route("api")]
public sealed class ProfileController : ControllerBase
{
    [HttpGet("profile")]
    public Profile GetProfile() => new("John Doe", 30, new Address("Anytown", "CA"));
}
```

### MVC content negotiation

| Request | Result |
|---|---|
| `GET /api/profile` | `application/json` — unchanged default |
| `GET /api/profile` with `Accept: text/javascript` | `text/javascript; charset=utf-8`, JavaScript literal |
| `GET /api/profile` with `Accept: application/javascript` | same (legacy media type also supported) |
| `GET /api/profile?format=js` | JavaScript literal |
| `GET /api/profile?format=json` | `application/json` |
| `GET /api/profile?format=csv` | `application/json` — an unmapped format is ignored, never a 404 |
| `GET /api/profile` with `Accept: application/xml` | `application/xml` when the XML formatters are registered |

An action that pins its own content type (a single `ObjectResult.ContentTypes` entry or `[Produces(...)]`)
keeps it: the formatter never overrides an explicit choice.

## Minimal APIs

Add `.WithJavaScriptNegotiation()` to an endpoint or route group. This example is a complete
`Program.cs` for an ASP.NET Core web project with the package installed.

```csharp
using ProQualEx.JavaScriptFormatters.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddJavaScriptSerializer();

var app = builder.Build();

var api = app.MapGroup("/api").WithJavaScriptNegotiation();
api.MapGet("/profile", () => new Profile("John Doe", 30));
app.MapGet("/featured", () => new Profile("Jane Doe", 28).ToJavaScript());

app.Run();

public sealed record Profile(string Name, int Age);
```

`AddJavaScriptSerializer()` is required for Minimal APIs; `AddJavaScriptFormatters()` already calls it for MVC.
The web package resolves `IJavaScriptSerializer` from the container, so a custom registration made first
replaces the default.

Request `GET /api/profile?format=js` or send `Accept: text/javascript` to get JavaScript.
Use `.ToJavaScript()` to opt in on an individual returned value, as shown by `/featured`.
The route group preserves explicit results such as `Results.NotFound()`. Negotiated responses
include `Vary: Accept`. Minimal APIs ignore `Accept` quality values. Add `.Produces<T>()` metadata
if the JavaScript response should appear in OpenAPI.

## Configuration

```csharp
using ProQualEx.JavaScriptFormatters.Core;
using ProQualEx.JavaScriptFormatters.Web;

builder.Services
    .AddControllers()
    .AddJavaScriptFormatters(options =>
    {
        options.WriteIndented = false;
        options.VariableKind = JavaScriptVariableKind.Let;
        options.DefaultVariableName = "data";
    });
```

| Option | Default | Effect |
|---|---|---|
| `WriteIndented` | `true` | Multi-line with 4-space indentation, or a single compact line. |
| `QuotePropertyNames` | `false` | `false` drops the quotes for keys that are valid JavaScript identifiers; `true` always quotes. |
| `VariableKind` | `Const` | `const`, `let` or `var`. |
| `DefaultVariableName` | `"value"` | Name used when the result type carries no usable name (primitives, `object`, `System` types, anonymous types) or when the derived name would be invalid. |
| `ExportAsDefault` | `false` | Writes `export default { ... };` for ES modules instead of a declaration; the variable name is then unused. |

Output is always UTF-8 and always ends with a semicolon.

## Variable name

The name comes from the result's declared type, camel-cased with `JsonNamingPolicy.CamelCase`:
`Profile` → `const profile = ...`, `Dictionary<,>` → `dictionary`, `Profile[]` → the element name
`profile`. The type name is used as-is apart from the casing, so a DTO called `ProfileResponse` yields
`profileResponse`. Nullable wrappers are unwrapped. Anything that cannot produce a legal identifier —
primitives, `object`, framework types, anonymous types, or a type whose camel-cased name is a reserved
word — falls back to `DefaultVariableName`, and an unusable `DefaultVariableName` falls back to `"value"`.

## Caching and proxies

A negotiated response is a different representation of the same URL, so anything that caches by URL alone
can hand a JSON body to a JavaScript client or the reverse. This package always answers with
`Vary: Accept`, but the *server-side* cache key is still yours to declare:

```csharp
options.AddPolicy("profile", builder => builder
    .Expire(TimeSpan.FromMinutes(5))
    .SetVaryByRouteValue("version", "slug")
    .SetVaryByQuery("locale", "format")
    .SetVaryByHeader("Accept"));
```

## Key and value rules

- Keys are written bare only when they match `[A-Za-z_$][A-Za-z0-9_$]*` and are not a JavaScript reserved
  or future-reserved word (`default`, `class`, `new`, `typeof`, …). Anything else stays quoted, including
  keys with `-`, spaces, digits at the start, or non-ASCII letters.
- `__proto__`, `constructor` and `prototype` are emitted as **computed** keys — `{ ["__proto__"]: value }` —
  because a bare `__proto__:` in an object literal replaces the prototype instead of adding a property.
- Strings use the configured `System.Text.Json` encoder, so JSON escaping is already JavaScript-safe. The
  formatter hardens two cases that JSON allows but JavaScript must not see raw: `</` becomes `<\/` (so a
  value cannot close an enclosing `<script>` block, even with `UnsafeRelaxedJsonEscaping`) and U+2028 /
  U+2029 become `\u2028` / `\u2029`.
- Numbers reuse the digits the serializer produced (no reformatting, no precision loss). Booleans become
  `true`/`false`, `null` becomes `null`, and empty objects and arrays become `{}` and `[]`.

## JavaScriptSerializer

For console applications, jobs, file generation, embedded scripts or tests there is a direct serializer
that does not depend on ASP.NET Core, and it is the only place where you can name the binding yourself:

```csharp
string script = JavaScriptSerializer.Serialize(profile, typeof(Profile));      // const profile = { ... };
string named  = JavaScriptSerializer.Serialize(profile, "hero");               // const hero = { ... };
string fromJson = JavaScriptSerializer.Serialize(json, "hero");                // json is parsed, then written
byte[] utf8   = JavaScriptSerializer.SerializeToUtf8Bytes(profile);
await JavaScriptSerializer.SerializeToStreamAsync(stream, profile);
```

Every method is also on `IJavaScriptSerializer`, implemented by `JavaScriptSerializerService`, which
delegates to the static class.

A `string` argument is always parsed as JSON and throws `JsonException` when it is not valid JSON. To write a
string as a string value, pass it as an `object`: `Serialize((object)text)`. A JSON string without a variable
name is declared with `DefaultVariableName`.

A `variableName` that cannot legally be a binding name (spaces, digits up front, reserved words) falls
back to `DefaultVariableName`, then to `"value"`, so the output is always syntactically valid.

## Limitations

- Responses only: there is no matching input formatter, so POSTing a JavaScript literal is not supported.
- Values JSON cannot express (a `NaN` double, for example) follow whatever the shared JSON options do, so
  the output can only contain what JSON serialization already allows.

## Building and testing

Use the .NET 11 SDK from the repository root.

```sh
dotnet restore ProQualEx.JavaScriptFormatters.slnx
dotnet build ProQualEx.JavaScriptFormatters.slnx -c Release --no-restore
dotnet test ProQualEx.JavaScriptFormatters.slnx -c Release --no-build
dotnet format ProQualEx.JavaScriptFormatters.slnx --no-restore --verify-no-changes
dotnet pack src/ProQualEx.JavaScriptFormatters.Core/ProQualEx.JavaScriptFormatters.Core.csproj -c Release --no-build -o artifacts
dotnet pack src/ProQualEx.JavaScriptFormatters.Web/ProQualEx.JavaScriptFormatters.Web.csproj -c Release --no-build -o artifacts
```

`tests/ProQualEx.JavaScriptFormatters.Tests` covers the writer, identifier rules, variable naming, and
serializer of the core package. `tests/ProQualEx.JavaScriptFormatters.IntegrationTests` uses Kestrel to
exercise the web package's MVC and Minimal API content negotiation.

## Publishing

Push a release tag such as `v1.0.0` or run the **Publish NuGet package** workflow manually with a
version. The workflow builds, tests, checks formatting, packs both packages with that version, and publishes
them to NuGet.org. The web package depends on the same version of the core package, so always release
them together.
Configure a NuGet Trusted Publishing policy for `.github/workflows/publish-nuget.yml` and set the
`NUGET_USER` repository secret to the NuGet.org account name. Maintain the csproj version in source
control for local packs.
