namespace RemoteStore.Licensing;

/// <summary>
/// Represents the result of a license validation operation.
/// </summary>
public sealed record LicenseValidationResult
{
    /// <summary>
    /// Gets a value indicating whether the license is valid for the requested product and module.
    /// </summary>
    public bool IsValid { get; init; }

    /// <summary>
    /// Gets the validation error code when validation fails.
    /// </summary>
    public string? ErrorCode { get; init; }

    /// <summary>
    /// Gets a human-readable validation message.
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    /// Gets the expiration date when the license has an explicit expiration.
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// Gets the licensed product identifier.
    /// </summary>
    public string? ProductId { get; init; }

    /// <summary>
    /// Gets the licensed module identifier.
    /// </summary>
    public string? ModuleId { get; init; }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    /// <param name="productId">The product identifier.</param>
    /// <param name="moduleId">The module identifier, if applicable.</param>
    /// <param name="expiresAt">The expiration date, if applicable.</param>
    /// <returns>A successful validation result.</returns>
    /// <example>
    /// <code>
    /// var result = LicenseValidationResult.Valid("remotestore", "catalog");
    /// </code>
    /// </example>
    public static LicenseValidationResult Valid(
        string productId,
        string? moduleId = null,
        DateTimeOffset? expiresAt = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);

        return new()
        {
            IsValid = true,
            ProductId = productId,
            ModuleId = moduleId,
            ExpiresAt = expiresAt
        };
    }

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    /// <param name="errorCode">The stable validation error code.</param>
    /// <param name="message">The human-readable validation message.</param>
    /// <returns>A failed validation result.</returns>
    /// <example>
    /// <code>
    /// var result = LicenseValidationResult.Invalid("license.missing", "No license was provided.");
    /// </code>
    /// </example>
    public static LicenseValidationResult Invalid(string errorCode, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        return new()
        {
            IsValid = false,
            ErrorCode = errorCode,
            Message = message
        };
    }
}
