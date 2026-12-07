using Bookmark.WinForms.Domain;
using Bookmark.WinForms.Tests.Infrastructure;

namespace Bookmark.WinForms.Tests.Repositories;

public class GroupRepositoryTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddAsync_PersisteGrupoEGeraId()
    {
        var repository = _db.CreateGroupRepository();

        var group = await repository.AddAsync(new GroupModel { Name = "Trabalho", Sequence = 2 });

        Assert.True(group.Id > 0);
        var stored = await repository.GetByIdAsync(group.Id);
        Assert.NotNull(stored);
        Assert.Equal("Trabalho", stored.Name);
        Assert.Equal(2, stored.Sequence);
    }

    [Fact]
    public async Task GetByIdAsync_IdInexistente_RetornaNull()
    {
        var repository = _db.CreateGroupRepository();

        Assert.Null(await repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAllAsync_RetornaTodosOsGrupos()
    {
        await _db.SeedGroupAsync("A", 1);
        await _db.SeedGroupAsync("B", 2);
        var repository = _db.CreateGroupRepository();

        var groups = await repository.GetAllAsync();

        Assert.Equal(2, groups.Count);
        Assert.Contains(groups, g => g.Name == "A");
        Assert.Contains(groups, g => g.Name == "B");
    }

    [Fact]
    public async Task UpdateAsync_AlteraNomeESequencia()
    {
        var seeded = await _db.SeedGroupAsync("Antigo", 1);
        var repository = _db.CreateGroupRepository();

        seeded.Name = "Novo";
        seeded.Sequence = 5;
        await repository.UpdateAsync(seeded);

        var stored = await repository.GetByIdAsync(seeded.Id);
        Assert.NotNull(stored);
        Assert.Equal("Novo", stored.Name);
        Assert.Equal(5, stored.Sequence);
    }

    [Fact]
    public async Task DeleteAsync_RemoveGrupo()
    {
        var seeded = await _db.SeedGroupAsync();
        var repository = _db.CreateGroupRepository();

        await repository.DeleteAsync(seeded);

        Assert.Null(await repository.GetByIdAsync(seeded.Id));
    }

    [Fact]
    public async Task HasBookmarksAsync_SemBookmarks_RetornaFalse()
    {
        var group = await _db.SeedGroupAsync();
        var repository = _db.CreateGroupRepository();

        Assert.False(await repository.HasBookmarksAsync(group.Id));
    }

    [Fact]
    public async Task HasBookmarksAsync_ComBookmarks_RetornaTrue()
    {
        var group = await _db.SeedGroupAsync();
        await _db.SeedBookmarkAsync(group.Id);
        var repository = _db.CreateGroupRepository();

        Assert.True(await repository.HasBookmarksAsync(group.Id));
    }
}
