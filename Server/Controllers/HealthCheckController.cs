[Route("/api/health")]
public class HealthCheckController(IDbHealthCheckService dbHealthCheckService) : Controller
{
    [HttpGet("live")]
    public IActionResult Live()
    {
        return Ok("Success");
    }

    [HttpGet("ready")]
    public async Task<IActionResult> Ready()
    {
        if (!await dbHealthCheckService.AppDbCheck())
            return StatusCode(500, "AppDbContext could not to connect");

        return Ok("Success");
    }
}
