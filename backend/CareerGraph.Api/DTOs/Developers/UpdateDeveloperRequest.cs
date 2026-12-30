using System.ComponentModel.DataAnnotations;

namespace CareerGraph.Api.DTOs.Developers;

public class UpdateDeveloperRequest
{
    [Required(ErrorMessage = "Ime je obavezno.")]
    [StringLength(100, ErrorMessage = "Ime može imati najviše 100 karaktera.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Prezime je obavezno.")]
    [StringLength(100, ErrorMessage = "Prezime može imati najviše 100 karaktera.")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Grad može imati najviše 100 karaktera.")]
    public string? City { get; set; }

    [StringLength(2000, ErrorMessage = "Opis može imati najviše 2000 karaktera.")]
    public string? Bio { get; set; }
}