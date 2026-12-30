namespace CareerGraph.Api.DTOs.Employments;

public class EmploymentResponse
{
    public string Id { get; set; } = string.Empty;

    public string DeveloperId { get; set; } = string.Empty;

    public string DeveloperName { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    public string Position { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }
}