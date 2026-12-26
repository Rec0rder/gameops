namespace GameOps.Application.ClientVersions;

public interface IClientVersionPolicy
{
    public bool IsSupported(Version version);
}