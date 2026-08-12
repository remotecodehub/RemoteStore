using System.Reflection;

namespace RemoteStore;

/// <summary>
/// Identifies a documentation topic used by RemoteStore.
/// </summary>
public sealed class HelpTopic
{
    /// <summary>
    /// Gets the standard cron-expression help topic.
    /// </summary>
    public static HelpTopic CronExpressions { get; } = new("cron", "cron-expressions", "cron-ausdruck");

    /// <summary>
    /// Initializes a new instance of the <see cref="HelpTopic"/> class.
    /// </summary>
    /// <param name="name">The stable topic name.</param>
    /// <param name="enPath">The English documentation path.</param>
    /// <param name="dePath">The German documentation path.</param>
    /// <exception cref="ArgumentException">Thrown when a required value is empty or whitespace.</exception>
    public HelpTopic(string name, string enPath, string dePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(enPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(dePath);

        Name = name;
        EnPath = enPath;
        DePath = dePath;
    }

    /// <summary>
    /// Gets the stable topic name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the English documentation path.
    /// </summary>
    public string EnPath { get; }

    /// <summary>
    /// Gets the German documentation path.
    /// </summary>
    public string DePath { get; }
}

/// <summary>
/// Provides RemoteStore application version information and compatibility helpers.
/// </summary>
public static class RemoteStoreVersion
{
    private static readonly Version _infoVersion = GetInformationalVersion();
    private static readonly List<Version> _breakingChangesHistory = new();

    private const string HelpBaseUrl = "https://github.com/remotecodehub/RemoteStore/wiki/";

    /// <summary>
    /// Gets the current major and minor application version.
    /// </summary>
    public static string CurrentVersion => $"{_infoVersion.Major}.{_infoVersion.Minor}";

    /// <summary>
    /// Gets the complete application version.
    /// </summary>
    public static string CurrentFullVersion => _infoVersion.ToString();

    /// <summary>
    /// Gets the current application version as a <see cref="Version"/> instance.
    /// </summary>
    public static Version Version => _infoVersion;

    /// <summary>
    /// Determines whether an extension requiring the specified minimum application version
    /// is assumed to be compatible with the current RemoteStore version.
    /// </summary>
    /// <param name="minAppVersion">The minimum application version required by the extension.</param>
    /// <returns><see langword="true"/> when the extension is assumed to be compatible; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// Compatibility is assumed when the current version is equal to the required version,
    /// or when the current version is newer and no recorded breaking change occurred after
    /// the extension's minimum version.
    /// </remarks>
    /// <example>
    /// <code>
    /// var compatible = RemoteStoreVersion.IsAssumedCompatible(new Version(6, 4));
    /// </code>
    /// </example>
    public static bool IsAssumedCompatible(Version? minAppVersion)
    {
        if (minAppVersion is null || Version == minAppVersion)
        {
            return true;
        }

        if (Version < minAppVersion)
        {
            return false;
        }

        foreach (var version in _breakingChangesHistory)
        {
            if (version > minAppVersion)
            {
                return false;
            }

            if (version <= minAppVersion)
            {
                break;
            }
        }

        return true;
    }

    /// <summary>
    /// Generates a documentation URL for a help topic.
    /// </summary>
    /// <param name="languageCode">The language code, such as <c>en</c> or <c>de</c>.</param>
    /// <param name="topic">The documentation topic.</param>
    /// <returns>The generated documentation URL.</returns>
    public static string GenerateHelpUrl(string languageCode, HelpTopic topic)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);
        ArgumentNullException.ThrowIfNull(topic);

        var path = string.Equals(languageCode, "de", StringComparison.OrdinalIgnoreCase)
            ? topic.DePath
            : topic.EnPath;

        return GenerateHelpUrl(languageCode, path);
    }

    /// <summary>
    /// Generates a documentation URL for a path.
    /// </summary>
    /// <param name="languageCode">The language code used by the documentation system.</param>
    /// <param name="path">The documentation path.</param>
    /// <returns>The generated documentation URL.</returns>
    /// <example>
    /// <code>
    /// var url = RemoteStoreVersion.GenerateHelpUrl("en", "cron-expressions");
    /// </code>
    /// </example>
    public static string GenerateHelpUrl(string languageCode, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);
        var normalizedPath = path?.Trim().TrimStart('/', '\\') ?? string.Empty;
        return string.Concat(HelpBaseUrl, normalizedPath);
    }

    /// <summary>
    /// Gets the documentation space key associated with a language.
    /// </summary>
    /// <param name="languageCode">The language code.</param>
    /// <returns>The RemoteStore documentation space key.</returns>
    public static string GetUserGuideSpaceKey(string languageCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);
        return string.Equals(languageCode, "de", StringComparison.OrdinalIgnoreCase)
            ? "REMOTESTORE-DE"
            : "REMOTESTORE-EN";
    }

    private static Version GetInformationalVersion()
    {
        var value = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        return Version.TryParse(value?.Split('+', '-')[0], out var version)
            ? version
            : new Version(6, 4, 0, 0);
    }
}
