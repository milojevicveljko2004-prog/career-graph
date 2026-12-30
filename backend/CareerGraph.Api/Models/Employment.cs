namespace CareerGraph.Api.Models;

public class Employment
{
    public string Id { get; set; } = string.Empty;

    public string Position { get; set; } = string.Empty;

    // DateOnly zato sto pratimo datum zaposlenja, bez vremena u toku dana
    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; } // ako je null, angazman jos traje
}