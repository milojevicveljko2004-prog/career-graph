namespace CareerGraph.Api.Models;

public class Developer
{
    public string Id { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Bio { get; set; }
}