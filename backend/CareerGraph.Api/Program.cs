using Neo4j.Driver;
using CareerGraph.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// dodato za Swagger:
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IDriver>(_ =>
{
    var uri = builder.Configuration["Neo4j:Uri"]
        ?? throw new InvalidOperationException("Neo4j:Uri nije podesen.");

    var username = builder.Configuration["Neo4j:Username"]
        ?? throw new InvalidOperationException("Neo4j:Username nije podesen.");

    var password = builder.Configuration["Neo4j:Password"]
        ?? throw new InvalidOperationException("Neo4j:Password nije podesen.");

    return GraphDatabase.Driver(
        uri,
        AuthTokens.Basic(username, password));
});

builder.Services.AddScoped<DeveloperService>();
builder.Services.AddScoped<CompanyService>();
builder.Services.AddScoped<EmploymentService>();

var app = builder.Build();

// dodato za Swagger:
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");

app.MapControllers();

app.Run();