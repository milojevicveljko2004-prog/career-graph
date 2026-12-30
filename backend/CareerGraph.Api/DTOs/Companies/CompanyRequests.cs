using System.ComponentModel.DataAnnotations;

namespace CareerGraph.Api.DTOs.Companies;

public abstract class CompanyRequest : IValidatableObject
{
    [Required(ErrorMessage = "Naziv kompanije je obavezan.")]
    [StringLength(200, ErrorMessage = "Naziv može imati najviše 200 karaktera.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Grad može imati najviše 100 karaktera.")]
    public string? City { get; set; }

    [StringLength(150, ErrorMessage = "Oblast može imati najviše 150 karaktera.")]
    public string? Industry { get; set; }

    [StringLength(500, ErrorMessage = "Adresa sajta može imati najviše 500 karaktera.")]
    public string? Website { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Website))
        {
            yield break;
        }

        var valid = Uri.TryCreate(
            Website.Trim(),
            UriKind.Absolute,
            out var uri);

        if (!valid ||
            uri is null ||
            string.IsNullOrWhiteSpace(uri.Host) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            yield return new ValidationResult(
                "Unesite ispravnu HTTP ili HTTPS adresu, npr. https://example.com.",
                new[] { nameof(Website) });
        }
    }
}

public class CreateCompanyRequest : CompanyRequest
{
}

public class UpdateCompanyRequest : CompanyRequest
{
}