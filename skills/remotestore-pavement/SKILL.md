# RemoteStore pavement skill

## Goal

Port Smartstore 6.4.0 into RemoteStore incrementally while preserving the modular architecture and replacing the web presentation technology with Blazor WebAssembly and Razor Class Libraries.

## First-project rule

Always identify the first C# project in the Smartstore dependency graph that has no project references before copying dependent projects. Use it as the baseline rebranding sample. Preserve source behavior and public API shape as closely as possible while changing only application-owned branding and dependencies that are explicitly prohibited.

## Rebranding

- `Smartstore` application-owned namespaces and project names become `RemoteStore`.
- Keep third-party package names, external namespaces, protocol identifiers, license attribution, and historical references unchanged.
- Do not modify `submodules/Smartstore`.

## Blazor rule

- The UI target is Blazor WebAssembly.
- Do not introduce MVC views, Razor Pages, ViewComponents, TagHelpers, or server-side Razor UI.
- REST endpoints may use ASP.NET Core controller infrastructure, but those controllers must never render HTML.
- Plugin UI projects are Razor Class Libraries and are discovered through the existing modular/plugin mechanism.
- MudBlazor is the default UI component library.

## Licensing rule

- Never add a reference to `Smartstore.Licensing`.
- Use `RemoteStore.Licensing` as the application-owned licensing abstraction package.
- Keep licensing contracts independent from transport, storage, and commercial implementation details.

## Documentation rule

Every public type/member copied or rebranded must have en-US XML documentation. Add `<example>` documentation when the API has non-obvious usage. Every completed project gets a README.md in its project directory, next to its `.csproj`.

## Validation

For each pavement slice:

1. Restore the affected projects.
2. Build the affected projects.
3. Verify no forbidden MVC/Razor UI dependency entered the Blazor client path.
4. Verify public API documentation generation.
5. Verify project references remain in the intended dependency direction.
6. Verify module discovery is unchanged unless the task explicitly modifies presentation discovery.
