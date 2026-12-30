using System.ComponentModel.DataAnnotations;

namespace CareerGraph.Api.DTOs.Employments;

public abstract class EmploymentRequest : IValidatableObject
{
    [Required(ErrorMessage = "Programer je obavezan.")]
    [StringLength(100)]
    public string DeveloperId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kompanija je obavezna.")]
    [StringLength(100)]
    public string CompanyId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pozicija je obavezna.")]
    [StringLength(150, ErrorMessage = "Pozicija može imati najviše 150 karaktera.")]
    public string Position { get; set; } = string.Empty;

    // ? omogućava da zahtev ima vrednost null ako korisnik izostavi datum umesto da bude 0001-01-01
    // [Required] proverava tu vrednost i vraća grešku - ne dozvoljava null
    [Required(ErrorMessage = "Datum početka je obavezan.")]
    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartDate.HasValue &&
            EndDate.HasValue &&
            EndDate.Value < StartDate.Value)
        {
            yield return new ValidationResult(
                "Datum završetka ne može biti pre datuma početka.",
                new[] { nameof(EndDate) });
        }
    }
}

public class CreateEmploymentRequest : EmploymentRequest
{
}

public class UpdateEmploymentRequest : EmploymentRequest
{
}