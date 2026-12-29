using Microsoft.AspNetCore.Mvc;
using Neo4j.Driver;

namespace CareerGraph.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly IDriver _driver;
    private readonly IConfiguration _configuration;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        IDriver driver,
        IConfiguration configuration,
        ILogger<HealthController> logger)
    {
        _driver = driver;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var database = _configuration["Neo4j:Database"] ?? "neo4j";

            await using var session = _driver.AsyncSession(
                options => options.WithDatabase(database));

            var value = await session.ExecuteReadAsync(async transaction =>
            {
                var cursor = await transaction.RunAsync(
                    "RETURN 1 AS value");

                var record = await cursor.SingleAsync();

                return record["value"].As<int>();
            });

            return Ok(new
            {
                status = "ok",
                database = "Neo4j",
                connected = value == 1
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Provera konekcije sa Neo4j bazom nije uspela.");

            return StatusCode(503, new
            {
                status = "error",
                database = "Neo4j",
                connected = false
            });
        }
    }
}