namespace CareerGraph.Api.Models;

public class Company
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Industry { get; set; }

    public string? Website { get; set; }
}