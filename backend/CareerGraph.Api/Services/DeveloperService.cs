using CareerGraph.Api.DTOs.Developers;
using CareerGraph.Api.Models;
using Neo4j.Driver;

namespace CareerGraph.Api.Services;

public class DeveloperService
{
    private readonly IDriver _driver; // objekat za komunikaciju sa Neo4j bazom.
    private readonly string _database;

    public DeveloperService(
        IDriver driver,
        IConfiguration configuration)
    {
        _driver = driver;
        _database = configuration["Neo4j:Database"] ?? "neo4j";
    }

    // Kreiranje programera
    public async Task<Developer> CreateAsync(CreateDeveloperRequest request)
    {
        var developer = new Developer
        {
            Id = Guid.NewGuid().ToString(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            City = NormalizeOptional(request.City),
            Bio = NormalizeOptional(request.Bio)
        };

        const string query = """
            CREATE (d:Developer {
                id: $id,
                firstName: $firstName,
                lastName: $lastName,
                city: $city,
                bio: $bio
            })
            """;

        var parameters = new
        {
            id = developer.Id,
            firstName = developer.FirstName,
            lastName = developer.LastName,
            city = developer.City,
            bio = developer.Bio
        };

        // Otvaranje sesije za komunikaciju sa bazom
        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        // Izvrsava operaciju u transakciji za pisanje
        await session.ExecuteWriteAsync(async transaction =>
        {
            // Salje upit i parametre
            var cursor = await transaction.RunAsync(query, parameters);

            // Obradjuje rezultat upita do kraja
            return await cursor.ConsumeAsync();
        });

        return developer;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // Vrati sve programere
    public async Task<List<Developer>> GetAllAsync()
    {
        const string query = """
            MATCH (d:Developer)
            RETURN d
            ORDER BY d.lastName, d.firstName, d.id
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query);

            return await cursor.ToListAsync(
                record => MapDeveloper(record["d"].As<INode>()));
        });
    }

    // Vrati jednog programera po ID-ju
    public async Task<Developer?> GetByIdAsync(string id)
    {
        const string query = """
            MATCH (d:Developer {id: $id})
            RETURN d
            """;

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });

            var developers = await cursor.ToListAsync(
                record => MapDeveloper(record["d"].As<INode>()));

            return developers.SingleOrDefault();
        });
    }

    private static Developer MapDeveloper(INode node)
    {
        return new Developer
        {
            Id = node.Properties["id"].As<string>(),
            FirstName = node.Properties["firstName"].As<string>(),
            LastName = node.Properties["lastName"].As<string>(),
            City = GetOptionalString(node, "city"),
            Bio = GetOptionalString(node, "bio")
        };
    }

    private static string? GetOptionalString(INode node, string propertyName)
    {
        return node.Properties.TryGetValue(propertyName, out var value)
            ? value.As<string>()
            : null;
    }

    // Izmeni programera
    public async Task<Developer?> UpdateAsync(
        string id,
        UpdateDeveloperRequest request)
    {
        const string query = """
            MATCH (d:Developer {id: $id})
            SET d.firstName = $firstName,
                d.lastName = $lastName,
                d.city = $city,
                d.bio = $bio
            RETURN d
            """;

        var parameters = new
        {
            id,
            firstName = request.FirstName.Trim(),
            lastName = request.LastName.Trim(),
            city = NormalizeOptional(request.City),
            bio = NormalizeOptional(request.Bio)
        };

        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, parameters);

            var developers = await cursor.ToListAsync(
                record => MapDeveloper(record["d"].As<INode>()));

            return developers.SingleOrDefault();
        });
    }

    // Brisanje programera
    public async Task<DeleteDeveloperResult> DeleteAsync(string id)
    {
        // Brise programera samo ako nema nijednu vezu sa drugim cvorovima.
        // Petlja se izvrsava jednom ako programer nema veze, ili nijednom ako programer ima bar jednu vezu. 
        // if(relationshipCount == 0) onda obrisi programera.
        const string query = """
            MATCH (d:Developer {id: $id})
            OPTIONAL MATCH (d)-[r]-()
            WITH d, count(r) AS relationshipCount

            FOREACH (
                item IN CASE
                    WHEN relationshipCount = 0 THEN [1]
                    ELSE []
                END |
                DELETE d
            )

            RETURN relationshipCount
            """;

        // Komunikacija sa bazom
        await using var session = _driver.AsyncSession(
            options => options.WithDatabase(_database));

        return await session.ExecuteWriteAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync(query, new { id });

            var counts = await cursor.ToListAsync(
                record => record["relationshipCount"].As<long>());

            // Nismo nasli programera jer ne postoji
            if (counts.Count == 0)
            {
                return DeleteDeveloperResult.NotFound;
            }

            return counts[0] == 0
                ? DeleteDeveloperResult.Deleted // Programer je obrisan upitom
                : DeleteDeveloperResult.HasRelationships; // Upit nije obrisao programera jer ima veze
        });
    }
}