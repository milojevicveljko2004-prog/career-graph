using CareerGraph.Api.DTOs.Companies;
using CareerGraph.Api.Models;
using Neo4j.Driver;

namespace CareerGraph.Api.Services;

public enum DeleteCompanyResult
{
    Deleted,
    NotFound,
    HasRelationships
}

public class CompanyService
{
    private readonly IDriver _driver;
    private readonly string _database;

    public CompanyService(
        IDriver driver,
        IConfiguration configuration)
    {
        _driver = driver;
        _database = configuration["Neo4j:Database"] ?? "neo4j";
    }

    // Kreiranje kompanije
    public async Task<Company> CreateAsync(CreateCompanyRequest request)
    {
        var company = new Company
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name.Trim(),
            City = NormalizeOptional(request.City),
            Industry = NormalizeOptional(request.Industry),
            Website = NormalizeOptional(request.Website)
        };

        const string query = """
            CREATE (c:Company {
                id: $id,
                name: $name,
                city: $city,
                industry: $industry,
                website: $website
            })
            """;

        var parameters = new
        {
            id = company.Id,
            name = company.Name,
            city = company.City,
            industry = company.Industry,
            website = company.Website
        };

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, parameters);

            return await cursor.ConsumeAsync();
        });

        return company;
    }

    // Vrati sve kompanije
    public async Task<List<Company>> GetAllAsync()
    {
        const string query = """
            MATCH (c:Company)
            RETURN c
            ORDER BY c.name, c.id
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query);

            return await cursor.ToListAsync(
                record => MapCompany(record["c"].As<INode>()));
        });
    }

    // Vrati kompaniju po ID-ju
    public async Task<Company?> GetByIdAsync(string id)
    {
        const string query = """
            MATCH (c:Company {id: $id})
            RETURN c
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });

            var companies = await cursor.ToListAsync(
                record => MapCompany(record["c"].As<INode>()));

            return companies.SingleOrDefault();
        });
    }

    // Izmeni kompaniju
    public async Task<Company?> UpdateAsync(
        string id,
        UpdateCompanyRequest request)
    {
        const string query = """
            MATCH (c:Company {id: $id})
            SET c.name = $name,
                c.city = $city,
                c.industry = $industry,
                c.website = $website
            RETURN c
            """;

        var parameters = new
        {
            id,
            name = request.Name.Trim(),
            city = NormalizeOptional(request.City),
            industry = NormalizeOptional(request.Industry),
            website = NormalizeOptional(request.Website)
        };

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, parameters);

            var companies = await cursor.ToListAsync(
                record => MapCompany(record["c"].As<INode>()));

            return companies.SingleOrDefault();
        });
    }

    // Obrisi kompaniju
    public async Task<DeleteCompanyResult> DeleteAsync(string id)
    {
        // Brise se samo ako nema ni jednu vezu sa drugim cvorovima
        const string query = """
            MATCH (c:Company {id: $id})
            OPTIONAL MATCH (c)-[r]-()
            WITH c, count(r) AS relationshipCount

            FOREACH (
                item IN CASE
                    WHEN relationshipCount = 0 THEN [1]
                    ELSE []
                END |
                DELETE c
            )

            RETURN relationshipCount
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });

            var counts = await cursor.ToListAsync(
                record => record["relationshipCount"].As<long>());

            if (counts.Count == 0)
            {
                return DeleteCompanyResult.NotFound;
            }

            return counts[0] == 0
                ? DeleteCompanyResult.Deleted
                : DeleteCompanyResult.HasRelationships;
        });
    }

    private static Company MapCompany(INode node)
    {
        return new Company
        {
            Id = node.Properties["id"].As<string>(),
            Name = node.Properties["name"].As<string>(),
            City = GetOptionalString(node, "city"),
            Industry = GetOptionalString(node, "industry"),
            Website = GetOptionalString(node, "website")
        };
    }

    private static string? GetOptionalString(
        INode node,
        string propertyName)
    {
        return node.Properties.TryGetValue(propertyName, out var value)
            ? value.As<string>()
            : null;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}