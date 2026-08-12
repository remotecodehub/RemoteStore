# RemoteStore.Licensing

`RemoteStore.Licensing` is the licensing abstraction package for RemoteStore.

## Purpose

RemoteStore does not depend on `Smartstore.Licensing`. Instead, application code depends on the small `ILicenseValidator` contract and `LicenseValidationResult` value model defined here.

This project is intentionally a standalone class library so it can be packaged and distributed independently. A commercial or deployment-specific implementation can implement `ILicenseValidator` without adding proprietary licensing dependencies to the RemoteStore source tree.

## Example

```csharp
ILicenseValidator validator = new NoOpLicenseValidator();
var result = await validator.ValidateAsync(
    licenseKey: "development",
    productId: "remotestore",
    moduleId: "catalog",
    cancellationToken);

if (!result.IsValid)
{
    // Handle the license failure.
}
```

## API documentation

Public APIs are documented in XML using en-US terminology. The project enables `GenerateDocumentationFile` so the NuGet package can include its XML documentation.

## Packaging

```text
dotnet pack src/RemoteStore.Licensing/RemoteStore.Licensing.csproj -c Release
```
