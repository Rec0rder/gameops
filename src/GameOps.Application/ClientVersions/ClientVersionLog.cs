using Microsoft.Extensions.Logging;

namespace GameOps.Application.ClientVersions;

internal static partial class ClientVersionLog
{
    [LoggerMessage(LogLevel.Information,
        Message = "Client version {ClientVersion} is below the minimum supported version {MinimumSupportedVersion}")]
    public static partial void LogUnsupportedVersion(this ILogger logger, Version clientVersion,
        Version minimumSupportedVersion);
}