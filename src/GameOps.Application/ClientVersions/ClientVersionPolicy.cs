using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GameOps.Application.ClientVersions;

public class ClientVersionPolicy : IClientVersionPolicy
{
    private readonly ClientVersionOptions _versionOptions;
    private readonly ILogger<ClientVersionPolicy> _logger;

    public ClientVersionPolicy(IOptions<ClientVersionOptions> versionOptions, ILogger<ClientVersionPolicy> logger)
    {
        _versionOptions = versionOptions.Value;
        _logger = logger;
    }

    public bool IsSupported(Version version)
    {
        bool isSupported = version >= _versionOptions.MinimumSupportedVersion;

        if (!isSupported)
        {
            _logger.LogUnsupportedVersion(version, _versionOptions.MinimumSupportedVersion);
        }

        return isSupported;
    }
}