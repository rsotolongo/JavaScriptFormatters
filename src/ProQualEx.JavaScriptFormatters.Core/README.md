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

A `string` passed to `JavaScriptSerializer.Serialize` is parsed as JSON. Name the binding with `BindingName` in the options.

```csharp
using ProQualEx.JavaScriptFormatters.Core;

var json = """{"name":"John Doe","age":30,"address":{"city":"Anytown"}}""";

Console.WriteLine(JavaScriptSerializer.Serialize(json, new JavaScriptOutputFormatterOptions { BindingName = "profile" }));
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

Without a `BindingName` the binding is called `value`. Invalid JSON throws a `JsonException`, and a `null` string
throws `ArgumentNullException`:

```csharp
try
{
    JavaScriptSerializer.Serialize("{not json");
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"Invalid JSON: {exception.Message}");
}
```

### 2. Serialize .NET objects

Any object works. The binding name is derived from the type when it lives in a namespace
(`MyApp.Profile` becomes `profile`) and falls back to `value` for primitives, framework types, anonymous types and
types in the global namespace, such as a record declared in top-level statements. Set `BindingName` to avoid depending on that.

```csharp
var script = JavaScriptSerializer.Serialize(new Profile("John Doe", 30), formatterOptions: new JavaScriptOutputFormatterOptions { BindingName = "hero" });   // const hero = { ... };

public sealed record Profile(string Name, int Age);
```

To write a `string` as a string value instead of parsing it, pass it as an `object`:
`JavaScriptSerializer.Serialize((object)text)`.

### 3. Choose the output shape

```csharp
var options = new JavaScriptOutputFormatterOptions
{
    WriteCompacted = true,                 // one line instead of 4-space indentation
    DeclarationKind = JavaScriptDeclarationKind.Let,
    BindingName = "profile",              // used whatever the type; null derives it from the type
    // QuotePropertyNames = true,          // always quote keys
    // ExportAsDefault = true,             // export default { ... };
};

Console.WriteLine(JavaScriptSerializer.Serialize(json, options));
// let profile = {name:"John Doe",age:30,address:{city:"Anytown"}};
```

`JavaScriptOutputFormatterOptions` is described in [Configuration](#configuration).

### 4. Write a file

```csharp
await File.WriteAllTextAsync("profile.js", JavaScriptSerializer.Serialize(json, new JavaScriptOutputFormatterOptions { BindingName = "profile" }));
```

The output always ends with a semicolon.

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
    public string Export(Profile profile) => serializer.Serialize(profile, formatterOptions: new JavaScriptOutputFormatterOptions { BindingName = "profile" });
}
```

With the generic host, call `builder.Services.AddJavaScriptSerializer()` on `Host.CreateApplicationBuilder(args)`
and take `IJavaScriptSerializer` in a constructor.

## Configuration

`JavaScriptOutputFormatterOptions` controls how the literal is written. Pass it to any `Serialize` method, as in
the console guide above.

| Option | Default | Effect |
|---|---|---|
| `WriteCompacted` | `false` | `false` writes multiple lines with 4-space indentation; `true` writes a single line without whitespace. |
| `QuotePropertyNames` | `false` | `false` drops the quotes for keys that are valid JavaScript identifiers; `true` always quotes. |
| `DeclarationKind` | `Const` | `const`, `let` or `var`. |
| `BindingName` | `null` | Name written in front of the literal, whatever the type. When `null`, the name is derived from the type, and `"value"` is the last resort. A name that is not a valid identifier is ignored. |
| `ExportAsDefault` | `false` | Writes `export default { ... };` for ES modules instead of a declaration; the binding name is then unused. |

Output always ends with a semicolon.

## Binding name

The name comes from the result's declared type, camel-cased with `JsonNamingPolicy.CamelCase`:
`Profile` → `const profile = ...`, `Dictionary<,>` → `dictionary`, `Profile[]` → the element name
`profile`. The type name is used as-is apart from the casing, so a DTO called `ProfileResponse` yields
`profileResponse`. Nullable wrappers are unwrapped. Anything that cannot produce a legal identifier —
primitives, `object`, framework types, anonymous types, or a type whose camel-cased name is a reserved
word — falls back to `"value"`.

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
that does not depend on ASP.NET Core:

```csharp
string script = JavaScriptSerializer.Serialize(profile, declaredType: typeof(Profile));      // const profile = { ... };
string named  = JavaScriptSerializer.Serialize(profile, formatterOptions: new() { BindingName = "hero" });   // const hero = { ... };
string fromJson = JavaScriptSerializer.Serialize(json);                // json is parsed, then written
```

Every method is also on `IJavaScriptSerializer`, implemented by `JavaScriptSerializerService`, which
delegates to the static class.

A `string` argument is always parsed as JSON and throws `JsonException` when it is not valid JSON. To write a
string as a string value, pass it as an `object`: `Serialize((object)text)`. A JSON string is declared with `BindingName`, or `value` when it is not set.

A `BindingName` that cannot legally be a binding name (spaces, digits up front, reserved words) is ignored:
the name is then derived from the type, and `"value"` is the last resort, so the output is always syntactically valid.

## Limitations

- Values JSON cannot express (a `NaN` double, for example) follow whatever the shared JSON options do, so
  the output can only contain what JSON serialization already allows.
- Output only: there is no parser that reads a JavaScript literal back into a value.

## Source and license

[Repository](https://github.com/rsotolongo/JavaScriptFormatters) · MIT license
