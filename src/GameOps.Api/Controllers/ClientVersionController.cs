using GameOps.Application.ClientVersions;

using Microsoft.AspNetCore.Mvc;

namespace GameOps.Api.Controllers;

[ApiController]
[Route("client-version")]
public class ClientVersionController : ControllerBase
{
    private readonly IClientVersionPolicy _clientVersionPolicy;

    public ClientVersionController(IClientVersionPolicy clientVersionPolicy)
    {
        _clientVersionPolicy = clientVersionPolicy;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] Version version)
    {
        return Ok(_clientVersionPolicy.IsSupported(version));
    }
}