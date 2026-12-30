namespace CareerGraph.Api.Models;

public class Skill
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    // Za proveru duplikata. Npr. "REACT" i "react" su duplikati.
    public string NormalizedName { get; set; } = string.Empty;
}