using RecipeFinder.Web.Services;
using RecipeFinder.Tests.TestHelpers;

namespace RecipeFinder.Tests.Services;

public sealed class FavoritesServiceTests
{
    private static FavoritesService Create(MockJSRuntime js) => new(js);

    // ── Add persists ─────────────────────────────────────────
    [Fact]
    public async Task AddFavoriteAsync_NewId_PersistedAndReturned()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);

        await svc.AddFavoriteAsync("recipe-01");

        var ids = await svc.GetFavoriteIdsAsync();
        Assert.Contains("recipe-01", ids);
    }

    // ── Add idempotency ──────────────────────────────────────
    [Fact]
    public async Task AddFavoriteAsync_DuplicateId_NoDuplicateStored()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);

        await svc.AddFavoriteAsync("recipe-01");
        await svc.AddFavoriteAsync("recipe-01");

        var ids = await svc.GetFavoriteIdsAsync();
        Assert.Single(ids);
    }

    // ── Remove ───────────────────────────────────────────────
    [Fact]
    public async Task RemoveFavoriteAsync_ExistingId_Removed()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);
        await svc.AddFavoriteAsync("recipe-01");

        await svc.RemoveFavoriteAsync("recipe-01");

        var ids = await svc.GetFavoriteIdsAsync();
        Assert.Empty(ids);
    }

    // ── Remove absent is no-op ───────────────────────────────
    [Fact]
    public async Task RemoveFavoriteAsync_AbsentId_NoError()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);

        var ex = await Record.ExceptionAsync(async () => await svc.RemoveFavoriteAsync("nonexistent"));
        Assert.Null(ex);
    }

    // ── Toggle: add then remove ──────────────────────────────
    [Fact]
    public async Task ToggleFavoriteAsync_AddThenRemove_StateCorrect()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);

        var addedState   = await svc.ToggleFavoriteAsync("recipe-01");
        var removedState = await svc.ToggleFavoriteAsync("recipe-01");

        Assert.True(addedState);
        Assert.False(removedState);
        Assert.Empty(await svc.GetFavoriteIdsAsync());
    }

    // ── IsFavorite ───────────────────────────────────────────
    [Fact]
    public async Task IsFavoriteAsync_AfterAdd_ReturnsTrue()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);
        await svc.AddFavoriteAsync("recipe-01");

        Assert.True(await svc.IsFavoriteAsync("recipe-01"));
    }

    [Fact]
    public async Task IsFavoriteAsync_NotAdded_ReturnsFalse()
    {
        var js = new MockJSRuntime();
        var svc = Create(js);

        Assert.False(await svc.IsFavoriteAsync("recipe-01"));
    }

    // ── Pre-render / SSR guard ───────────────────────────────
    [Fact]
    public async Task GetFavoriteIdsAsync_SSRPhase_ReturnsEmptyWithoutThrowing()
    {
        var ssrJs = MockJSRuntime.CreateSsrSimulator();
        var svc = new FavoritesService(ssrJs);

        var ids = await svc.GetFavoriteIdsAsync();

        Assert.Empty(ids);
    }
}
