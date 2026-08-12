namespace RemoteStore.Licensing;

/// <summary>
/// Provides a no-op license validator for deployments that do not require license enforcement.
/// </summary>
/// <remarks>
/// This implementation is useful for development, community, and test deployments.
/// Production deployments that require licensing should register their own
/// <see cref="ILicenseValidator"/> implementation.
/// </remarks>
public sealed class NoOpLicenseValidator : ILicenseValidator
{
    /// <inheritdoc />
    public ValueTask<LicenseValidationResult> ValidateAsync(
        string licenseKey,
        string productId,
        string? moduleId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        cancellationToken.ThrowIfCancellationRequested();

        return ValueTask.FromResult(LicenseValidationResult.Valid(productId, moduleId));
    }
}
