# RemoteStore dependency graph

The first pavement slice uses the Smartstore 6.4.0 base library (`src/Smartstore`) as the first project in the application dependency graph that does not reference another application-owned project. Its `.csproj` contains framework/package references but no `<ProjectReference>` entries. The migrated project is `src/RemoteStore/RemoteStore.csproj`.

The source project references `Smartstore.Build/Smartstore.Common.props` and ASP.NET Core shared framework support, plus external packages. fileciteturn15file0L2-L6

The migrated project is intended to remain a reusable base library. MVC-specific source under `Smartstore/Mvc` is excluded from the first Blazor-first slice because the RemoteStore UI must not acquire a dependency on the legacy MVC presentation helpers.
