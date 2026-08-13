using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using NSubstitute;
using RecipeFinder.Web.Models;
using RecipeFinder.Web.Services;

namespace RecipeFinder.Tests.Services;

public sealed class RecipeCatalogServiceTests
{
    private static ILogger<RecipeCatalogService> CreateLogger()
        => Substitute.For<ILogger<RecipeCatalogService>>();

    private static IWebHostEnvironment CreateEnv(string webRootPath)
    {
        var env = Substitute.For<IWebHostEnvironment>();
        env.WebRootPath.Returns(webRootPath);
        return env;
    }

    private static void WriteFixture(Recipe[] recipes, string dir)
    {
        Directory.CreateDirectory(Path.Combine(dir, "data"));
        var path = Path.Combine(dir, "data", "recipes.json");
        File.WriteAllText(path, JsonSerializer.Serialize(recipes, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }

    private static Recipe MakeRecipe(string id) => new()
    {
        Id                  = id,
        Title               = $"Title {id}",
        Description         = "desc",
        Ingredients         = ["egg"],
        Steps               = ["step 1"],
        CookingTimeMinutes  = 10,
        Summary             = "summary"
    };

    [Fact]
    public void Constructor_LoadsAllEightRecipes()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var recipes = Enumerable.Range(1, 8).Select(i => MakeRecipe($"recipe-{i:D2}")).ToArray();
        WriteFixture(recipes, dir);

        var svc = new RecipeCatalogService(CreateEnv(dir), CreateLogger());

        Assert.Equal(8, svc.GetAll().Count);
    }

    [Fact]
    public void GetById_KnownId_ReturnsRecipe()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var recipes = Enumerable.Range(1, 6).Select(i => MakeRecipe($"recipe-{i:D2}")).ToArray();
        WriteFixture(recipes, dir);

        var svc = new RecipeCatalogService(CreateEnv(dir), CreateLogger());

        var result = svc.GetById("recipe-03");
        Assert.NotNull(result);
        Assert.Equal("recipe-03", result.Id);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        WriteFixture(Enumerable.Range(1, 6).Select(i => MakeRecipe($"r-{i}")).ToArray(), dir);

        var svc = new RecipeCatalogService(CreateEnv(dir), CreateLogger());

        Assert.Null(svc.GetById("nonexistent"));
    }

    [Fact]
    public void Constructor_FiveRecipes_Throws()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        WriteFixture(Enumerable.Range(1, 5).Select(i => MakeRecipe($"r-{i}")).ToArray(), dir);

        Assert.Throws<InvalidOperationException>(() => new RecipeCatalogService(CreateEnv(dir), CreateLogger()));
    }

    [Fact]
    public void Constructor_NineRecipes_Throws()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        WriteFixture(Enumerable.Range(1, 9).Select(i => MakeRecipe($"r-{i}")).ToArray(), dir);

        Assert.Throws<InvalidOperationException>(() => new RecipeCatalogService(CreateEnv(dir), CreateLogger()));
    }

    [Fact]
    public void Constructor_DuplicateIds_Throws()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var recipes = Enumerable.Range(1, 5).Select(_ => MakeRecipe("same-id"))
                                             .Append(MakeRecipe("unique")).ToArray();
        WriteFixture(recipes, dir);

        Assert.Throws<InvalidOperationException>(() => new RecipeCatalogService(CreateEnv(dir), CreateLogger()));

    }

    [Fact]
    public void Constructor_MalformedJson_ThrowsInvalidOperationWithContext()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(Path.Combine(dir, "data"));
        var path = Path.Combine(dir, "data", "recipes.json");
        File.WriteAllText(path, "{ this is not valid json }");

        Assert.Throws<InvalidOperationException>(() => new RecipeCatalogService(CreateEnv(dir), CreateLogger()));
    }
}
