using CareerGraph.Api.DTOs.Companies;
using CareerGraph.Api.Models;
using CareerGraph.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareerGraph.Api.Controllers;

[ApiController]
[Route("api/companies")]
public class CompaniesController : ControllerBase
{
    private readonly CompanyService _companyService;

    public CompaniesController(CompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Company), StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
        // Kreiraj kompaniju
    public async Task<ActionResult<Company>> Create(
        [FromBody] CreateCompanyRequest request)
    {
        var company = await _companyService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = company.Id },
            company);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Company>), StatusCodes.Status200OK)]
    // Vrati sve kompanije
    public async Task<ActionResult<List<Company>>> GetAll()
    {
        var companies = await _companyService.GetAllAsync();

        return Ok(companies);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Company), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Vrati jednu kompaniju po ID-ju
    public async Task<ActionResult<Company>> GetById(string id)
    {
        var company = await _companyService.GetByIdAsync(id);

        if (company is null)
        {
            return CompanyNotFound(id);
        }

        return Ok(company);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Company), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
        // Izmeni kompaniju
    public async Task<ActionResult<Company>> Update(string id, [FromBody] UpdateCompanyRequest request)
    {
        var company = await _companyService.UpdateAsync(id, request);

        if (company is null)
        {
            return CompanyNotFound(id);
        }

        return Ok(company);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
        // Obrisi kompaniju
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _companyService.DeleteAsync(id);

        if (result == DeleteCompanyResult.NotFound)
        {
            return CompanyNotFound(id);
        }

        if (result == DeleteCompanyResult.HasRelationships)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Brisanje nije dozvoljeno.",
                detail: "Prvo uklonite angažmane i ostale veze kompanije.");
        }

        return NoContent();
    }

    private ObjectResult CompanyNotFound(string id)
    {
        return Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Kompanija nije pronađena.",
            detail: $"Ne postoji kompanija sa identifikatorom '{id}'.");
    }
}