# JavaScript Formatters

The solution targets .NET 11. Use the .NET 11 SDK and run commands from the repository root.

- The library lives in `src/ProQualEx.JavaScriptFormatters`. Use `ProQualEx.JavaScriptFormatters` for library code and the corresponding project namespace for tests.
- Unit tests cover serialization, literal writing, and identifier rules. Integration tests use Kestrel to cover MVC and Minimal API content negotiation.
- Keep package versions in `Directory.Packages.props`. Use stable versions.
- Match existing style and keep changes focused. Use a single return per method and reserve comments for constraints that code alone cannot explain.
- Keep warnings as errors. Resolve analyzer diagnostics in code and preserve `.editorconfig` unless a narrowly scoped exception is unavoidable.
- Keep the current branch. Create branches or commits only when requested, and use the user's authorship for commits.
- Check whether README examples need updating and record the outcome, verification, and next step in `HANDOFF.md`.

## Verification

```sh
dotnet restore ProQualEx.JavaScriptFormatters.slnx
dotnet build ProQualEx.JavaScriptFormatters.slnx -c Release --no-restore
dotnet test ProQualEx.JavaScriptFormatters.slnx -c Release --no-build
dotnet format ProQualEx.JavaScriptFormatters.slnx --no-restore --verify-no-changes
```

For release changes, also run the pack command in the README and inspect the resulting package.
