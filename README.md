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

Two packages, so a console application never takes an ASP.NET Core dependency:

| Package | Use it for | Documentation |
|---|---|---|
| `ProQualEx.JavaScriptFormatters.Core` | Console apps, jobs and libraries: `JavaScriptSerializer`, the `IJavaScriptSerializer` contract, its DI registration and the literal options. No package dependencies. | [Core README](src/ProQualEx.JavaScriptFormatters.Core/README.md) |
| `ProQualEx.JavaScriptFormatters.Web` | ASP.NET Core MVC formatter and Minimal API negotiation. Depends on the core package and the `Microsoft.AspNetCore.App` framework. | [Web README](src/ProQualEx.JavaScriptFormatters.Web/README.md) |

Both target `net11.0` and serialize with `System.Text.Json`, reusing the application's configured
`JsonSerializerOptions`.

## Quick start

Console application:

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Core
```

```csharp
using ProQualEx.JavaScriptFormatters.Core;

Console.WriteLine(JavaScriptSerializer.Serialize("""{"name":"John Doe","age":30}""", new JavaScriptOutputFormatterOptions { BindingName = "profile" }));
```

ASP.NET Core:

```sh
dotnet add package ProQualEx.JavaScriptFormatters.Web
```

```csharp
using ProQualEx.JavaScriptFormatters.Web;

builder.Services.AddControllers().AddJavaScriptFormatters();
```

Then request `GET /api/profile?format=js` or send `Accept: text/javascript`. Minimal APIs, options, caching and the
complete guides are in the package READMEs linked above.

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

`tests/ProQualEx.JavaScriptFormatters.Tests` covers the writer, identifier rules, binding naming, and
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
