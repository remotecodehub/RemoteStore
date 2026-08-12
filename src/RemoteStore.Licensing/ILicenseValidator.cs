namespace RemoteStore.Licensing;

/// <summary>
/// Defines a provider that validates RemoteStore licenses.
/// </summary>
/// <remarks>
/// The interface deliberately contains no implementation or transport details.
/// Applications can provide a local, remote, or commercial implementation without
/// making RemoteStore.Core depend on a specific licensing service.
/// </remarks>
public interface ILicenseValidator
{
    /// <summary>
    /// Validates a license for a product and optional module.
    /// </summary>
    /// <param name="licenseKey">The license key to validate.</param>
    /// <param name="productId">The product identifier.</param>
    /// <param name="moduleId">The optional module identifier.</param>
    /// <param name="cancellationToken">A token used to cancel validation.</param>
    /// <returns>The validation result.</returns>
    /// <example>
    /// <code>
    /// var result = await validator.ValidateAsync(
    ///     licenseKey,
    ///     "remotestore",
    ///     "catalog",
    ///     cancellationToken);
    /// </code>
    /// </example>
    ValueTask<LicenseValidationResult> ValidateAsync(
        string licenseKey,
        string productId,
        string? moduleId = null,
        CancellationToken cancellationToken = default);
}
