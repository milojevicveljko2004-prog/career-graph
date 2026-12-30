using CareerGraph.Api.DTOs.Employments;
using CareerGraph.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareerGraph.Api.Controllers;

[ApiController]
[Route("api/employments")]
public class EmploymentsController : ControllerBase
{
    private readonly EmploymentService _employmentService;

    public EmploymentsController(EmploymentService employmentService)
    {
        _employmentService = employmentService;
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(EmploymentResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Kreiranje angazmana
    public async Task<ActionResult<EmploymentResponse>> Create(
        [FromBody] CreateEmploymentRequest request)
    {
        try
        {
            var employment = await _employmentService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employment.Id },
                employment);
        }
        catch (EmploymentResourceNotFoundException exception)
        {
            return MissingResource(exception.Message);
        }
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(List<EmploymentResponse>),
        StatusCodes.Status200OK)]
        // Vrati sve angazmane
    public async Task<ActionResult<List<EmploymentResponse>>> GetAll([FromQuery] string? developerId, [FromQuery] string? companyId)
    {
        var employments = await _employmentService.GetAllAsync(
            developerId,
            companyId);

        return Ok(employments);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(
        typeof(EmploymentResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Vrati jedan angazman po ID-ju
    public async Task<ActionResult<EmploymentResponse>> GetById(string id)
    {
        var employment = await _employmentService.GetByIdAsync(id);

        if (employment is null)
        {
            return MissingResource("Angažman nije pronađen.");
        }

        return Ok(employment);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(
        typeof(EmploymentResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Izmeni angazman
    public async Task<ActionResult<EmploymentResponse>> Update(string id, [FromBody] UpdateEmploymentRequest request)
    {
        try
        {
            var employment = await _employmentService.UpdateAsync(
                id,
                request);

            return Ok(employment);
        }
        catch (EmploymentResourceNotFoundException exception)
        {
            return MissingResource(exception.Message);
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Obrisi angazman
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _employmentService.DeleteAsync(id);

        if (!deleted)
        {
            return MissingResource("Angažman nije pronađen.");
        }

        return NoContent();
    }

    private ObjectResult MissingResource(string detail)
    {
        return Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Podatak nije pronađen.",
            detail: detail);
    }
}