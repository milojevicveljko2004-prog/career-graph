using CareerGraph.Api.DTOs.Developers;
using CareerGraph.Api.Models;
using CareerGraph.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareerGraph.Api.Controllers;

[ApiController]
[Route("api/developers")]
public class DevelopersController : ControllerBase
{
    private readonly DeveloperService _developerService;

    public DevelopersController(DeveloperService developerService)
    {
        _developerService = developerService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Developer), StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
        // Kreiranje programera
    public async Task<ActionResult<Developer>> Create([FromBody] CreateDeveloperRequest request)
    {
        var developer = await _developerService.CreateAsync(request);

        return StatusCode(StatusCodes.Status201Created, developer);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Developer>), StatusCodes.Status200OK)]
    // Vrati sve programere
    public async Task<ActionResult<List<Developer>>> GetAll()
    {
        var developers = await _developerService.GetAllAsync();

        return Ok(developers);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Developer), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Vrati jednog programera po ID-ju
    public async Task<ActionResult<Developer>> GetById(string id)
    {
        var developer = await _developerService.GetByIdAsync(id);

        if (developer is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Programer nije pronadjen.",
                detail: $"Ne postoji programer sa identifikatorom '{id}'.");
        }

        return Ok(developer);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Developer), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Izmeni programera
    public async Task<ActionResult<Developer>> Update(string id, [FromBody] UpdateDeveloperRequest request)
    {
        var developer = await _developerService.UpdateAsync(id, request);

        if (developer is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Programer nije pronađen.",
                detail: $"Ne postoji programer sa identifikatorom '{id}'.");
        }

        return Ok(developer);
    }

    // Brisanje programera
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _developerService.DeleteAsync(id);

        if (result == DeleteDeveloperResult.NotFound)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Programer nije pronadjen.",
                detail: $"Ne postoji programer sa identifikatorom '{id}'.");
        }

        if (result == DeleteDeveloperResult.HasRelationships)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Brisanje nije dozvoljeno.",
                detail: "Prvo uklonite angažmane i ostale veze programera.");
        }

        return NoContent();
    }
}