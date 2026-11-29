# ProQualEx.JavaScriptFormatters.Core

Write any .NET value, or any JSON text, as a **JavaScript object literal** from a console application, a job
or a library. It uses `System.Text.Json`, has no package dependencies and does not reference ASP.NET Core.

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

- Targets `net11.0`.
- Serializes with `System.Text.Json`, so naming policy, converters, encoders and ignore rules of the
  `JsonSerializerOptions` you pass all apply.
- No regular expressions over the payload: the value is serialized to JSON, parsed with `JsonDocument`,
  then re-emitted token by token.
- For ASP.NET Core MVC and Minimal APIs, use [ProQualEx.JavaScriptFormatters.Web](https://github.com/rsotolongo/JavaScriptFormatters/blob/main/src/ProQualEx.JavaScriptFormatters.Web/README.md), which builds on this package.

## Installation

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Core
```

Import `ProQualEx.JavaScriptFormatters.Core` for the serializer, the options and the dependency injection helper.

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

## Configuration

`JavaScriptOutputFormatterOptions` controls how the literal is written. Pass it to any `Serialize` method, as in
the console guide above.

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

- Values JSON cannot express (a `NaN` double, for example) follow whatever the shared JSON options do, so
  the output can only contain what JSON serialization already allows.
- Output only: there is no parser that reads a JavaScript literal back into a value.

## Source and license

[Repository](https://github.com/rsotolongo/JavaScriptFormatters) · MIT license
