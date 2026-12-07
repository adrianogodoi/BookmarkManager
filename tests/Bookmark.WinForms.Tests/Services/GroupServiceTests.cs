using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Tests.Services;

public class GroupServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly GroupService _service;

    public GroupServiceTests()
    {
        _service = new GroupService(_db.CreateGroupRepository());
    }

    public void Dispose() => _db.Dispose();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task SaveAsync_NomeVazio_LancaArgumentException(string? name)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(0, name!, 1));
        Assert.Equal("O nome do grupo é obrigatório.", ex.Message);
    }

    [Fact]
    public async Task SaveAsync_IdZero_CriaGrupoComNomeSemEspacos()
    {
        var group = await _service.SaveAsync(0, "  Estudos  ", 3);

        Assert.True(group.Id > 0);
        Assert.Equal("Estudos", group.Name);
        Assert.Equal(3, group.Sequence);

        var all = await _service.ListAllAsync();
        Assert.Single(all);
    }

    [Fact]
    public async Task SaveAsync_IdExistente_AtualizaGrupo()
    {
        var seeded = await _db.SeedGroupAsync("Antigo", 1);

        var updated = await _service.SaveAsync(seeded.Id, " Novo ", 7);

        Assert.Equal(seeded.Id, updated.Id);
        Assert.Equal("Novo", updated.Name);
        Assert.Equal(7, updated.Sequence);

        var all = await _service.ListAllAsync();
        var single = Assert.Single(all);
        Assert.Equal("Novo", single.Name);
    }

    [Fact]
    public async Task SaveAsync_IdInexistente_LancaKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.SaveAsync(999, "Qualquer", 1));
    }

    [Fact]
    public async Task DeleteAsync_GrupoSemBookmarks_RemoveGrupo()
    {
        var seeded = await _db.SeedGroupAsync();

        await _service.DeleteAsync(seeded.Id);

        Assert.Empty(await _service.ListAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_IdInexistente_LancaKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_GrupoComBookmarks_LancaInvalidOperationExceptionENaoRemove()
    {
        var group = await _db.SeedGroupAsync("Favoritos");
        await _db.SeedBookmarkAsync(group.Id);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(group.Id));

        Assert.Contains("Favoritos", ex.Message);
        Assert.Single(await _service.ListAllAsync());
    }

    [Fact]
    public async Task ListAllAsync_BancoVazio_RetornaListaVazia()
    {
        Assert.Empty(await _service.ListAllAsync());
    }
}
