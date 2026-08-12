# RemoteStore Agent Instructions

## Mission

RemoteStore is a rebranded and Blazor-based evolution of Smartstore 6.4.0. The repository keeps Smartstore as the reference implementation in `submodules/Smartstore` and preserves its modular/plugin architecture.

The modernization target is the web UI: replace ASP.NET Core MVC/Razor Pages/Razor view presentation with Blazor while preserving domain, application, infrastructure, dependency-injection, module discovery, and plugin architecture unless a change is strictly required by the Blazor migration.

## Non-negotiable architecture rules

- Treat `submodules/Smartstore` at tag/commit `6.4.0` as the behavioral and structural reference.
- Do not redesign the modular architecture. Plugins/modules remain independently discoverable and loadable.
- RemoteStore web UI is Blazor. Do not introduce new MVC controllers for HTML rendering, Razor Views, Razor Pages, ViewComponents, TagHelpers, or `IRazorViewEngine`-based UI.
- UI projects/components use Razor Class Libraries where appropriate. Plugin projects containing UI must be Razor Class Libraries, not MVC/Razor View class libraries.
- MudBlazor is the default component library. Prefer MudBlazor components over handwritten HTML widgets when an equivalent exists.
- REST/API endpoints are separate from HTML UI. REST functionality is contributed by module-pluggable API controllers/endpoints using the existing module discovery mechanism; do not hard-code each plugin in the host.
- Preserve public behavior, routes, permissions, settings, localization, events, caching, persistence, and plugin contracts unless the migration explicitly requires an adaptation.
- Rebrand application-owned `Smartstore` identifiers to `RemoteStore` consistently in copied source, project names, namespaces, assembly names, configuration keys where applicable, generated metadata, and user-facing branding. Keep third-party/library names and historical references where technically or legally required.
- Do not copy the Smartstore repository as an ordinary nested source tree. `submodules/Smartstore` remains the reference submodule; migrated source belongs in the RemoteStore repository proper.

## Coding rules

- Target the repository's configured .NET version; do not silently downgrade frameworks or packages.
- Keep nullable reference types enabled and use modern C# idioms already established by the source.
- Prefer constructor dependency injection. Do not introduce service locator patterns.
- Use async/await and preserve cancellation-token flow on existing async boundaries.
- Comments and source documentation are en-US.
- Do not add compatibility MVC/Razor UI merely to make a migration build. Fix the underlying Blazor architecture.
- Keep JavaScript limited to browser capabilities that cannot reasonably be implemented in Blazor/C#; do not introduce another UI framework.

## Modernization skill / workflow

When implementing the RemoteStore pavement:

1. Inventory every C# project participating in the store web application and its module/plugin graph before copying code. Classify platform/core libraries, web infrastructure, web host, UI/Razor Class Libraries, modules/plugins, API modules, tests, and tooling.
2. Copy only required source into RemoteStore while preserving module boundaries. Do not modify the reference submodule.
3. Rebrand application-owned identifiers from Smartstore to RemoteStore. Do not rename external packages, namespaces, APIs, licenses, or third-party attribution.
4. For each migrated UI project, replace MVC/Razor Views with `.razor` components; ViewComponents with components/services; TagHelpers with components; MVC HTML helpers with components/services; and Razor Pages with routed Blazor components.
5. Preserve authorization, localization, validation, settings, plugin behavior, routes, and module discovery.
6. Plugin UI remains a loadable module and is packaged as a Razor Class Library. Discover plugin UI through the existing module system rather than manual host registration.
7. REST API functionality must be contributed by modules through module discovery. API controllers/endpoints are allowed for REST behavior, but must never be used for HTML rendering.
8. After migration, remove obsolete MVC/Razor UI registrations and dependencies. Inspect for `AddControllersWithViews`, `AddRazorPages`, `AddMvc`, HTML-rendering `Controller`/`ControllerBase`, `ViewComponent`, `RazorViewEngine`, `IViewComponentHelper`, `ViewData`, `TempData`, MVC view locations, TagHelpers, and `.cshtml` UI files. `ControllerBase` may remain for REST APIs when appropriate.
9. Do not change domain/business rules, database architecture/migrations, module discovery architecture, or unrelated infrastructure.
10. Validate each migration slice with restore/build of affected projects, dependency-direction checks, module discovery checks, Blazor route/component discovery checks, API discovery checks, and focused tests where available.

## Validation and Git

- A successful build alone is not sufficient if MVC HTML rendering remains active in the migrated UI path.
- Do not hide failures by suppressing analyzers, weakening errors, or removing functionality.
- Work on the requested feature branch unless a task explicitly requires a direct main commit.
- Keep commits focused and explain architectural changes in commit messages.
- Never rewrite history or force-push unless explicitly requested.
