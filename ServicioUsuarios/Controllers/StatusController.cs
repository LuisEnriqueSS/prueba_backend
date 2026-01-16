using Microsoft.AspNetCore.Mvc;
using ServicioUsuarios.Models;

namespace ServicioUsuarios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    private const string ServiceName = "ServicioUsuarios";
    private const string Version = "1.0.0";

    [HttpGet]
    public IActionResult Get()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var response = new StatusResponse("running", ServiceName, Version, environment, DateTime.UtcNow);
        return Ok(response);
    }
}
