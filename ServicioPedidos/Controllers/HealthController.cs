using Microsoft.AspNetCore.Mvc;
using ServicioPedidos.Models;

namespace ServicioPedidos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private const string ServiceName = "ServicioPedidos";

    [HttpGet]
    public IActionResult Get()
    {
        var response = new HealthResponse("healthy", ServiceName, DateTime.UtcNow);
        return Ok(response);
    }
}
