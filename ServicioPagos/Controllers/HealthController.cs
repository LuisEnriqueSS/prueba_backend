using Microsoft.AspNetCore.Mvc;
using ServicioPagos.Models;

namespace ServicioPagos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private const string ServiceName = "ServicioPagos";

    [HttpGet]
    public IActionResult Get()
    {
        var response = new HealthResponse("healthy", ServiceName, DateTime.UtcNow);
        return Ok(response);
    }
}
