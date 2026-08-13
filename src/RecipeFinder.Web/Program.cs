using RecipeFinder.Web.Components;
using RecipeFinder.Web.Services;
using RecipeFinder.Web.State;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IRecipeCatalogService, RecipeCatalogService>();
builder.Services.AddSingleton<IIngredientNormalizer, IngredientNormalizer>();
builder.Services.AddSingleton<IRecipeMatchingService, RecipeMatchingService>();
builder.Services.AddScoped<SearchState>();
builder.Services.AddScoped<IFavoritesService, FavoritesService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
