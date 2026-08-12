# RemoteStore.Core

`RemoteStore.Core` is the framework/base library for RemoteStore. It contains reusable platform, domain-support, infrastructure-abstraction, HTTP, caching, scheduling, imaging, JSON, routing, and utility primitives ported from Smartstore 6.4.0.

## Migration scope

This project is intentionally independent from the RemoteStore web presentation layer. MVC-specific helper code is not included. Blazor WebAssembly UI projects should reference this library only through contracts and functionality that are compatible with the target runtime.

The Smartstore 6.4.0 source remains available under `submodules/Smartstore` as the migration reference and is not modified by this project.

## Licensing abstraction

RemoteStore must not depend on `Smartstore.Licensing`. Licensing contracts used by application-owned code are represented by the independently distributable `RemoteStore.Licensing` package. This keeps the core project free from a dependency on Smartstore's proprietary licensing assembly.

## Documentation

All public APIs introduced or rebranded in this project must have XML documentation in en-US. Public API examples should be included in XML documentation when they clarify expected usage.

## Build

```text
dotnet build src/RemoteStore/RemoteStore.csproj
```

The repository-level solution and build pipeline may impose additional properties or package versions.
