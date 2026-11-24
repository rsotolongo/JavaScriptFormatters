# ProQualEx.JavaScriptFormatters

An ASP.NET Core MVC output formatter that writes an action result as a **JavaScript object literal**
instead of JSON, so a script tag can consume an endpoint directly:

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

It is a normal `TextOutputFormatter`, so it participates in standard content negotiation. Nothing about
the action changes, and the JSON and XML formatters keep their behavior — **JSON remains the default**.

- Targets `net11.0`, no package dependencies (only the `Microsoft.AspNetCore.App` framework reference).
- Serializes with `System.Text.Json`, **reusing the application's configured `JsonSerializerOptions`**
  (naming policy, converters, encoders, ignore rules all apply).
- No regular expressions over the payload: the value is serialized to JSON, parsed with `JsonDocument`,
  then re-emitted token by token.

## Installation

```sh
dotnet add package ProQualEx.JavaScriptFormatters
```

Import `ProQualEx.JavaScriptFormatters` to use the registration methods, Minimal API extensions, and serializer.

## Registration

```csharp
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

## Content negotiation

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

## Configuration

```csharp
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

## Minimal APIs (no controllers)

Minimal API endpoints do not run the MVC formatter pipeline, so the package also ships instruments that
need no controllers, no `AddControllers()` and no per-endpoint plumbing:

```csharp
// 1. Negotiate for one endpoint, or for a whole group:
app.MapGet("api/profile", () => service.GetProfile()).WithJavaScriptNegotiation();
app.MapGroup("api").WithJavaScriptNegotiation();          // applies to every endpoint in the group

// 2. Or opt in on the value itself:
app.MapGet("api/profile", () => service.GetProfile().ToJavaScript());
```

Both return JSON as before and only rewrite the response when the client asks for JavaScript. Endpoints
that already return an explicit `IResult` (`Results.NotFound()`, `TypedResults.Created(...)`) are left
untouched by the group convention, so their status codes and headers survive. Every instrument also sets
`Vary: Accept` on the response, so shared caches cannot mix the two representations.

Minimal API negotiation selects JavaScript for `?format=js` or when the `Accept` header lists a JavaScript
media type. It ignores quality values. Add `.Produces<T>()` metadata if the JavaScript response should
appear in OpenAPI.

## JavaScriptSerializer

For jobs, file generation, embedded scripts or tests there is a direct serializer, and it is the only
place where you can name the binding yourself:

```csharp
string script = JavaScriptSerializer.Serialize(profile, typeof(Profile));      // const profile = { ... };
string named  = JavaScriptSerializer.Serialize(profile, "hero");               // const hero = { ... };
byte[] utf8   = JavaScriptSerializer.SerializeToUtf8Bytes(profile);
await JavaScriptSerializer.SerializeToStreamAsync(stream, profile);
```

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
dotnet pack src/ProQualEx.JavaScriptFormatters/ProQualEx.JavaScriptFormatters.csproj -c Release --no-build -o artifacts
```

`tests/ProQualEx.JavaScriptFormatters.Tests` covers the writer, identifier rules, variable naming, and
serializer. `tests/ProQualEx.JavaScriptFormatters.IntegrationTests` uses Kestrel to exercise MVC and
Minimal API content negotiation.

## Publishing

Push a release tag such as `v1.0.0` or run the **Publish NuGet package** workflow manually with a
version. The workflow builds, tests, checks formatting, packs the library, and publishes to NuGet.org.
Configure a NuGet Trusted Publishing policy for `.github/workflows/publish-nuget.yml` and set the
`NUGET_USER` repository secret to the NuGet.org account name. Maintain the csproj version in source
control for local packs.
