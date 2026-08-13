using RecipeFinder.Web.Models;

namespace RecipeFinder.Web.Services;

public interface IRecipeCatalogService
{
    IReadOnlyList<Recipe> GetAll();
    Recipe? GetById(string id);
}
