using Microsoft.AspNetCore.Mvc;
using ServicioUsuarios.Models;

namespace ServicioUsuarios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private const string ServiceName = "ServicioUsuarios";

    [HttpGet]
    public IActionResult Get()
    {
        var response = new HealthResponse("healthy", ServiceName, DateTime.UtcNow);
        return Ok(response);
    }
}
