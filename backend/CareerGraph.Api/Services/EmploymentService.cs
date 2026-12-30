using System.Globalization;
using CareerGraph.Api.DTOs.Employments;
using Neo4j.Driver;

namespace CareerGraph.Api.Services;

public class EmploymentResourceNotFoundException : Exception
{
    public EmploymentResourceNotFoundException(string message)
        : base(message)
    {
    }
}

public class EmploymentService
{
    private readonly IDriver _driver;
    private readonly string _database;

    private const string ReturnFields = """
        RETURN e.id AS id,
               d.id AS developerId,
               d.firstName + ' ' + d.lastName AS developerName,
               c.id AS companyId,
               c.name AS companyName,
               e.position AS position,
               toString(e.startDate) AS startDate,
               toString(e.endDate) AS endDate
        """;

    public EmploymentService(
        IDriver driver,
        IConfiguration configuration)
    {
        _driver = driver;
        _database = configuration["Neo4j:Database"] ?? "neo4j";
    }

    // Kreiranje angazmana
    public async Task<EmploymentResponse> CreateAsync(CreateEmploymentRequest request)
    {
        var id = Guid.NewGuid().ToString();
        var parameters = BuildParameters(id, request);

        const string query = """
            MATCH (d:Developer {id: $developerId})
            MATCH (c:Company {id: $companyId})

            CREATE (e:Employment {
                id: $id,
                position: $position,
                startDate: date($startDate),
                endDate: date($endDate)
            })

            CREATE (d)-[:HAS_EMPLOYMENT]->(e)
            CREATE (e)-[:AT_COMPANY]->(c)
            """ + "\n" + ReturnFields;

        // Otvaranje sesije za komunikaciju sa bazom
        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            await EnsureReferencesExistAsync(transaction, request);

            // Salje upit i parametre
            var cursor = await transaction.RunAsync(query, parameters);

            // Obradjuje rezultat upita do kraja
            var results = await cursor.ToListAsync(MapEmployment);

            return results.SingleOrDefault()
                ?? throw new EmploymentResourceNotFoundException(
                    "Programer ili kompanija više nisu dostupni.");
        });
    }

    // Vrati sve angazmane
    public async Task<List<EmploymentResponse>> GetAllAsync(string? developerId = null, string? companyId = null)
    {
        // Koristimo null za oba parametra i to dogovoreno znaci: nemoj da filtriras po ovom podatku
        // I zato se vracaju svi angazmani
        const string query = """
            MATCH (d:Developer)-[:HAS_EMPLOYMENT]->
                  (e:Employment)-[:AT_COMPANY]->(c:Company)

            WHERE ($developerId IS NULL OR d.id = $developerId)
              AND ($companyId IS NULL OR c.id = $companyId)
            """ + "\n" + ReturnFields + """

            
            ORDER BY startDate DESC, id
            """;

        var parameters = new
        {
            developerId = NormalizeOptional(developerId),
            companyId = NormalizeOptional(companyId)
        };

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, parameters);

            return await cursor.ToListAsync(MapEmployment);
        });
    }

    // Vrati jedan angazman po ID-ju
    public async Task<EmploymentResponse?> GetByIdAsync(string id)
    {
        const string query = """
            MATCH (d:Developer)-[:HAS_EMPLOYMENT]->
                  (e:Employment {id: $id})-[:AT_COMPANY]->(c:Company)
            """ + "\n" + ReturnFields;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });

            var results = await cursor.ToListAsync(MapEmployment);

            return results.SingleOrDefault();
        });
    }

    // Izmeni angazman
    public async Task<EmploymentResponse> UpdateAsync(string id, UpdateEmploymentRequest request)
    {
        const string query = """
            MATCH (:Developer)-[oldDeveloperLink:HAS_EMPLOYMENT]->
                  (e:Employment {id: $id})
                  -[oldCompanyLink:AT_COMPANY]->(:Company)

            MATCH (d:Developer {id: $developerId})
            MATCH (c:Company {id: $companyId})

            SET e.position = $position,
                e.startDate = date($startDate),
                e.endDate = date($endDate)

            DELETE oldDeveloperLink, oldCompanyLink

            CREATE (d)-[:HAS_EMPLOYMENT]->(e)
            CREATE (e)-[:AT_COMPANY]->(c)
            """ + "\n" + ReturnFields;

        var parameters = BuildParameters(id, request);

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            await EnsureExistsAsync(
                transaction,
                """
                MATCH (e:Employment {id: $id})
                RETURN e.id AS id
                """,
                id,
                "Angažman nije pronađen.");

            await EnsureReferencesExistAsync(transaction, request);

            var cursor = await transaction.RunAsync(query, parameters);

            var results = await cursor.ToListAsync(MapEmployment);

            return results.SingleOrDefault()
                ?? throw new EmploymentResourceNotFoundException(
                    "Angažman ili njegovi povezani podaci nisu pronađeni.");
        });
    }

    // Obrisi angazman
    public async Task<bool> DeleteAsync(string id)
    {
        const string query = """
            MATCH (e:Employment {id: $id})
            DETACH DELETE e
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });
            var summary = await cursor.ConsumeAsync();

            return summary.Counters.NodesDeleted > 0;
        });
    }

    // Provera da li programer i kompanija postoje u bazi pre cuvanja angazmana
    private static async Task EnsureReferencesExistAsync(
        IAsyncQueryRunner transaction,
        EmploymentRequest request)
    {
        await EnsureExistsAsync(
            transaction,
            """
            MATCH (d:Developer {id: $id})
            RETURN d.id AS id
            """,
            request.DeveloperId.Trim(),
            "Izabrani programer ne postoji.");

        await EnsureExistsAsync(
            transaction,
            """
            MATCH (c:Company {id: $id})
            RETURN c.id AS id
            """,
            request.CompanyId.Trim(),
            "Izabrana kompanija ne postoji.");
    }

    // Pomocna f-ja za f-ju iznad
    private static async Task EnsureExistsAsync(
        IAsyncQueryRunner transaction,
        string query,
        string id,
        string errorMessage)
    {
        var cursor = await transaction.RunAsync(query, new { id });

        var ids = await cursor.ToListAsync(
            record => record["id"].As<string>());

        if (ids.Count == 0)
        {
            throw new EmploymentResourceNotFoundException(errorMessage);
        }
    }

    private static object BuildParameters(
        string id,
        EmploymentRequest request)
    {
        return new
        {
            id,
            developerId = request.DeveloperId.Trim(),
            companyId = request.CompanyId.Trim(),
            position = request.Position.Trim(),
            startDate = request.StartDate!.Value.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture),
            endDate = request.EndDate?.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture)
        };
    }

    private static EmploymentResponse MapEmployment(IRecord record)
    {
        return new EmploymentResponse
        {
            Id = record["id"].As<string>(),
            DeveloperId = record["developerId"].As<string>(),
            DeveloperName = record["developerName"].As<string>(),
            CompanyId = record["companyId"].As<string>(),
            CompanyName = record["companyName"].As<string>(),
            Position = record["position"].As<string>(),
            StartDate = ParseDate(record["startDate"].As<string>()),
            EndDate = record["endDate"] is null
                ? null
                : ParseDate(record["endDate"].As<string>())
        };
    }

    private static DateOnly ParseDate(string value)
    {
        return DateOnly.ParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}