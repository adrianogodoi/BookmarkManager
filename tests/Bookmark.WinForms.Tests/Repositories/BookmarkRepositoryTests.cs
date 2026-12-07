using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bookmark.WinForms.Tests.Repositories;

public class BookmarkRepositoryTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddAsync_PersisteBookmarkEGeraId()
    {
        var group = await _db.SeedGroupAsync();
        var repository = _db.CreateBookmarkRepository();
        var now = DateTime.UtcNow;

        var bookmark = await repository.AddAsync(new BookmarkModel
        {
            GroupId = group.Id,
            Title = "Docs",
            Url = "https://learn.microsoft.com",
            Description = "Documentação",
            CreatedAt = now,
            UpdatedAt = now
        });

        Assert.True(bookmark.Id > 0);
        var stored = await repository.GetByIdAsync(bookmark.Id);
        Assert.NotNull(stored);
        Assert.Equal("Docs", stored.Title);
        Assert.Equal("https://learn.microsoft.com", stored.Url);
        Assert.Equal("Documentação", stored.Description);
        Assert.Equal(group.Id, stored.GroupId);
    }

    [Fact]
    public async Task AddAsync_GrupoInexistente_LancaDbUpdateException()
    {
        var repository = _db.CreateBookmarkRepository();

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddAsync(new BookmarkModel
        {
            GroupId = 999,
            Title = "Órfão",
            Url = "https://example.com",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        }));
    }

    [Fact]
    public async Task GetByIdAsync_IdInexistente_RetornaNull()
    {
        var repository = _db.CreateBookmarkRepository();

        Assert.Null(await repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAllAsync_SemFiltro_RetornaTodosOrdenadosPorUpdatedAtDesc()
    {
        var group1 = await _db.SeedGroupAsync("G1");
        var group2 = await _db.SeedGroupAsync("G2");
        var baseDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        await _db.SeedBookmarkAsync(group1.Id, "Antigo", updatedAt: baseDate);
        await _db.SeedBookmarkAsync(group2.Id, "Recente", updatedAt: baseDate.AddDays(2));
        await _db.SeedBookmarkAsync(group1.Id, "Meio", updatedAt: baseDate.AddDays(1));
        var repository = _db.CreateBookmarkRepository();

        var bookmarks = await repository.GetAllAsync();

        Assert.Equal(["Recente", "Meio", "Antigo"], bookmarks.Select(b => b.Title));
    }

    [Fact]
    public async Task GetAllAsync_ComGroupId_RetornaApenasDoGrupo()
    {
        var group1 = await _db.SeedGroupAsync("G1");
        var group2 = await _db.SeedGroupAsync("G2");
        await _db.SeedBookmarkAsync(group1.Id, "Do G1");
        await _db.SeedBookmarkAsync(group2.Id, "Do G2");
        var repository = _db.CreateBookmarkRepository();

        var bookmarks = await repository.GetAllAsync(group1.Id);

        var single = Assert.Single(bookmarks);
        Assert.Equal("Do G1", single.Title);
    }

    [Fact]
    public async Task UpdateAsync_AlteraCampos()
    {
        var group = await _db.SeedGroupAsync();
        var seeded = await _db.SeedBookmarkAsync(group.Id, "Original");
        var repository = _db.CreateBookmarkRepository();

        seeded.Title = "Alterado";
        seeded.Url = "https://alterado.com";
        await repository.UpdateAsync(seeded);

        var stored = await repository.GetByIdAsync(seeded.Id);
        Assert.NotNull(stored);
        Assert.Equal("Alterado", stored.Title);
        Assert.Equal("https://alterado.com", stored.Url);
    }

    [Fact]
    public async Task DeleteAsync_RemoveBookmark()
    {
        var group = await _db.SeedGroupAsync();
        var seeded = await _db.SeedBookmarkAsync(group.Id);
        var repository = _db.CreateBookmarkRepository();

        await repository.DeleteAsync(seeded);

        Assert.Null(await repository.GetByIdAsync(seeded.Id));
    }
}
