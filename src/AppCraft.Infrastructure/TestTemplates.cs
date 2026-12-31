namespace AppCraft.Infrastructure.Data;

internal static class TestTemplates
{
    public const string Csproj = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <Nullable>enable</Nullable>
            <ImplicitUsings>enable</ImplicitUsings>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Microsoft.NET.Test.Sdk" Version="*" />
            <PackageReference Include="xunit" Version="*" />
            <PackageReference Include="xunit.runner.visualstudio" Version="*" />
          </ItemGroup>
          <ItemGroup>
            <ProjectReference Include="../GeneratedApp.csproj" />
          </ItemGroup>
        </Project>
        """;

    public const string Tests = """
        using Generated.Commands;
        using Generated.Handlers;
        using Generated.Interfaces;
        using Generated.Models;
        using Generated.Queries;
        using Xunit;

        namespace Generated.Tests;

        // pretend database that lives in memory
        public class Fake{{ name }}Store : I{{ name }}Store
        {
            public List<{{ name }}> Items { get; } = [];

            public Task Add({{ name }} item, CancellationToken ct)
            {
                Items.Add(item);
                return Task.CompletedTask;
            }

            public Task<bool> Delete(Guid id, CancellationToken ct) =>
                Task.FromResult(Items.RemoveAll(x => x.Id == id) > 0);

            public Task<IEnumerable<{{ name }}>> List(CancellationToken ct) =>
                Task.FromResult<IEnumerable<{{ name }}>>(Items);
        }

        public class {{ name }}Tests
        {
            private readonly Fake{{ name }}Store _store = new();

            private static Create{{ name }}Command Sample() =>
                new({{ for f in fields }}{{ f.sample }}{{ if !for.last }}, {{ end }}{{ end }});

            [Fact]
            public async Task Create_saves_the_item()
            {
                var command = Sample();

                var id = await new Create{{ name }}Handler(_store).Handle(command, CancellationToken.None);

                var saved = Assert.Single(_store.Items);
                Assert.Equal(id, saved.Id);
        {{~ for f in fields ~}}
                Assert.Equal(command.{{ f.name }}, saved.{{ f.name }});
        {{~ end ~}}
            }

            [Fact]
            public async Task Delete_removes_the_item()
            {
                var id = await new Create{{ name }}Handler(_store).Handle(Sample(), CancellationToken.None);

                var deleted = await new Delete{{ name }}Handler(_store)
                    .Handle(new Delete{{ name }}Command(id), CancellationToken.None);

                Assert.True(deleted);
                Assert.Empty(_store.Items);
            }

            [Fact]
            public async Task Delete_returns_false_for_unknown_id()
            {
                var deleted = await new Delete{{ name }}Handler(_store)
                    .Handle(new Delete{{ name }}Command(Guid.NewGuid()), CancellationToken.None);

                Assert.False(deleted);
            }

            [Fact]
            public async Task List_returns_all_items()
            {
                await new Create{{ name }}Handler(_store).Handle(Sample(), CancellationToken.None);
                await new Create{{ name }}Handler(_store).Handle(Sample(), CancellationToken.None);

                var items = await new List{{ name }}Handler(_store)
                    .Handle(new List{{ name }}Query(), CancellationToken.None);

                Assert.Equal(2, items.Count());
            }
        }
        """;
}