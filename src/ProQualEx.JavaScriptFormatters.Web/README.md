# ProQualEx.JavaScriptFormatters.Web

Return a **JavaScript object literal** from an ASP.NET Core MVC controller or Minimal API endpoint. Endpoints keep
serving JSON by default and return JavaScript when the client asks for `Accept: text/javascript` or `?format=js`.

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

- Targets `net11.0` and references the `Microsoft.AspNetCore.App` framework.
- Depends on [ProQualEx.JavaScriptFormatters.Core](https://github.com/rsotolongo/JavaScriptFormatters/blob/main/src/ProQualEx.JavaScriptFormatters.Core/README.md), which holds the serializer, the literal options
  and the key, value and binding-name rules.
- **Reuses the application's configured `JsonSerializerOptions`** (naming policy, converters, encoders, ignore rules).
- Writes through `IJavaScriptSerializer`, so you can register your own implementation.

## Installation

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Web
```

This brings the core package with it. Import `ProQualEx.JavaScriptFormatters.Web` for the registration methods and
the Minimal API extensions, and `ProQualEx.JavaScriptFormatters.Core` for `JavaScriptOutputFormatterOptions`,
`JavaScriptDeclarationKind` and `AddJavaScriptSerializer()`.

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
        options.WriteCompacted = true;
        options.DeclarationKind = JavaScriptDeclarationKind.Let;
    });

var literal = new JavaScriptOutputFormatterOptions { WriteCompacted = true };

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

A `<script>` tag sends `Accept: */*`, so select the format with the query string. The declared binding is then
available to the page's scripts.

```html
<script src="/api/profile?format=js"></script>
<script>
  console.log(profile.name);
</script>
```

The query string can override the literal options for a single request, which is handy for script tags:

| Key | Values | Overrides |
|---|---|---|
| `minimized` | `true` / `false` | `WriteCompacted`: `true` writes one line without whitespace, `false` forces indentation. |
| `quoted` | `true` / `false` | `QuotePropertyNames`. |
| `name` | a valid JavaScript identifier | `BindingName`. An invalid name is ignored. |
| `declaration` | `const`, `let` or `var` | `DeclarationKind`. |
| `export` | `true` / `false` | `ExportAsDefault`. |

Values are case-insensitive, and a missing or unrecognized value leaves the configured option alone. For example,
`/api/profile?format=js&name=hero&declaration=let&minimized=true` returns `let hero = {...};` on one line.

Use the `application/json` default for `fetch` calls, and `?format=js` for script tags. Add
`SetVaryByQuery("format", "minimized", "quoted", "name", "declaration", "export")` and `SetVaryByHeader("Accept")` to server-side cache policies, as described in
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
        options.WriteCompacted = true;
        options.DeclarationKind = JavaScriptDeclarationKind.Let;
        options.QuotePropertyNames = true;
    });
```

The options are the ones of `JavaScriptOutputFormatterOptions`; see the table, the binding-name rules and the
key and value rules in the [core package documentation](https://github.com/rsotolongo/JavaScriptFormatters/blob/main/src/ProQualEx.JavaScriptFormatters.Core/README.md).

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

## Limitations

- Responses only: there is no matching input formatter, so POSTing a JavaScript literal is not supported.
- Minimal APIs ignore `Accept` quality values; MVC lets content negotiation rank them.

## Source and license

[Repository](https://github.com/rsotolongo/JavaScriptFormatters) · MIT license
