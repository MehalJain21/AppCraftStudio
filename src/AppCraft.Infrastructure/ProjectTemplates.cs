namespace AppCraft.Infrastructure.Data;

internal static class ProjectTemplates
{
    public const string Csproj = """
        <Project Sdk="Microsoft.NET.Sdk.Web">
          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <Nullable>enable</Nullable>
            <ImplicitUsings>enable</ImplicitUsings>
            <DefaultItemExcludes>$(DefaultItemExcludes);client/**;Tests/**</DefaultItemExcludes>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Dapper" Version="*" />
            <PackageReference Include="Npgsql" Version="*" />
            <PackageReference Include="Swashbuckle.AspNetCore" Version="*" />
          </ItemGroup>
        </Project>
        """;

    public const string Settings = """
        {
          "ConnectionStrings": {
                       "Default": "Host=localhost;Database=generated_app;Username=postgres;Password=YOUR_PASSWORD"
          }
        }
        """;

    public const string Startup = """
        using Dapper;
        using Generated.Commands;
        using Generated.Data;
        using Generated.Handlers;
        using Generated.Interfaces;
        using Generated.Models;
        using Generated.Queries;
        using Npgsql;

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        {{~ for t in tables ~}}

        builder.Services.AddScoped<I{{ t }}Store, {{ t }}Store>();
        builder.Services.AddScoped<ICommandHandler<Create{{ t }}Command, Guid>, Create{{ t }}Handler>();
        builder.Services.AddScoped<ICommandHandler<Delete{{ t }}Command, bool>, Delete{{ t }}Handler>();
        builder.Services.AddScoped<IQueryHandler<List{{ t }}Query, IEnumerable<{{ t }}>>, List{{ t }}Handler>();
        {{~ end ~}}

        var app = builder.Build();

               // create the database tables on first run
        await using (var connection = new NpgsqlConnection(app.Configuration.GetConnectionString("Default")))
        {
            var folder = Path.Combine(app.Environment.ContentRootPath, "Database");

            foreach (var file in Directory.GetFiles(folder, "*.sql"))
                await connection.ExecuteAsync(await File.ReadAllTextAsync(file));

            // links run last, when every table already exists
            var links = Path.Combine(folder, "Links", "links.sql");
            if (File.Exists(links))
                await connection.ExecuteAsync(await File.ReadAllTextAsync(links));
        }

               app.UseSwagger();
        app.UseSwaggerUI();
        app.MapControllers();
        app.Run();
        """;
}