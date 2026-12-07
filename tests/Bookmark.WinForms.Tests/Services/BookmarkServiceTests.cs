using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Tests.Services;

public class BookmarkServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly BookmarkService _service;

    public BookmarkServiceTests()
    {
        _service = new BookmarkService(_db.CreateBookmarkRepository());
    }

    public void Dispose() => _db.Dispose();

    private static BookmarkModel NewBookmark(int groupId, string title = "Exemplo", string url = "https://example.com") =>
        new() { GroupId = groupId, Title = title, Url = url };

    // ---------- Validação ----------

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SaveAsync_TituloVazio_LancaArgumentException(string title)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(NewBookmark(1, title: title)));
        Assert.Equal("O título do Bookmark é obrigatório.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SaveAsync_UrlVazia_LancaArgumentException(string url)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(NewBookmark(1, url: url)));
        Assert.Equal("A URL do Bookmark é obrigatória.", ex.Message);
    }

    [Theory]
    [InlineData("example.com")]
    [InlineData("www.example.com")]
    [InlineData("ftp://example.com")]
    [InlineData("file:///C:/temp/a.txt")]
    [InlineData("javascript:alert(1)")]
    [InlineData("não é url")]
    public async Task SaveAsync_UrlInvalida_LancaArgumentException(string url)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(NewBookmark(1, url: url)));
        Assert.Equal("Informe uma URL válida começando com http:// ou https://.", ex.Message);
    }

    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://example.com/path?q=1#frag")]
    [InlineData("  https://example.com  ")]
    public async Task SaveAsync_UrlValida_Persiste(string url)
    {
        var group = await _db.SeedGroupAsync();

        var saved = await _service.SaveAsync(NewBookmark(group.Id, url: url));

        Assert.True(saved.Id > 0);
        Assert.Equal(url.Trim(), saved.Url);
    }

    // ---------- Inclusão ----------

    [Fact]
    public async Task SaveAsync_Novo_RemoveEspacosEDefineDatas()
    {
        var group = await _db.SeedGroupAsync();
        var before = DateTime.UtcNow;

        var saved = await _service.SaveAsync(NewBookmark(group.Id, "  Título  ", "  https://example.com  "));

        var after = DateTime.UtcNow;
        Assert.Equal("Título", saved.Title);
        Assert.Equal("https://example.com", saved.Url);
        Assert.InRange(saved.CreatedAt, before, after);
        Assert.Equal(saved.CreatedAt, saved.UpdatedAt);
    }

    // ---------- Atualização ----------

    [Fact]
    public async Task SaveAsync_Existente_AtualizaTituloEUpdatedAt()
    {
        var group = await _db.SeedGroupAsync();
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var seeded = await _db.SeedBookmarkAsync(group.Id, "Antigo", updatedAt: created);

        var updated = await _service.SaveAsync(new BookmarkModel
        {
            Id = seeded.Id,
            GroupId = group.Id,
            Title = " Novo ",
            Url = seeded.Url
        });

        Assert.Equal("Novo", updated.Title);
        Assert.True(updated.UpdatedAt > created);
        Assert.Equal(created, updated.CreatedAt);
    }

    [Fact]
    public async Task SaveAsync_Existente_AtualizaUrlDescricaoEGrupo()
    {
        var group1 = await _db.SeedGroupAsync("G1");
        var group2 = await _db.SeedGroupAsync("G2");
        var seeded = await _db.SeedBookmarkAsync(group1.Id, "Título", "https://antigo.com");

        await _service.SaveAsync(new BookmarkModel
        {
            Id = seeded.Id,
            GroupId = group2.Id,
            Title = "Título",
            Url = "https://novo.com",
            Description = "Nova descrição"
        });

        var stored = Assert.Single(await _service.ListAllAsync());
        Assert.Equal("https://novo.com", stored.Url);
        Assert.Equal("Nova descrição", stored.Description);
        Assert.Equal(group2.Id, stored.GroupId);
    }

    [Fact]
    public async Task SaveAsync_IdInexistente_LancaKeyNotFoundExceptionComId()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.SaveAsync(new BookmarkModel { Id = 999, GroupId = 1, Title = "X", Url = "https://x.com" }));

        Assert.Contains("999", ex.Message);
    }

    [Theory]
    [InlineData("  Uma descrição  ", "Uma descrição")]
    [InlineData("   ", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public async Task SaveAsync_Novo_NormalizaDescricao(string? descricao, string? esperado)
    {
        var group = await _db.SeedGroupAsync();
        var bookmark = NewBookmark(group.Id);
        bookmark.Description = descricao;

        await _service.SaveAsync(bookmark);

        Assert.Equal(esperado, Assert.Single(await _service.ListAllAsync()).Description);
    }

    [Fact]
    public async Task SaveAsync_Existente_ApagaDescricaoQuandoVazia()
    {
        var group = await _db.SeedGroupAsync();
        var saved = await _service.SaveAsync(new BookmarkModel
        {
            GroupId = group.Id, Title = "T", Url = "https://example.com", Description = "Antiga"
        });

        await _service.SaveAsync(new BookmarkModel
        {
            Id = saved.Id, GroupId = group.Id, Title = "T", Url = "https://example.com", Description = "  "
        });

        Assert.Null(Assert.Single(await _service.ListAllAsync()).Description);
    }

    [Fact]
    public async Task SaveAsync_Existente_UrlInvalida_NaoAlteraRegistro()
    {
        var group = await _db.SeedGroupAsync();
        var seeded = await _db.SeedBookmarkAsync(group.Id, "Título", "https://antigo.com");

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(new BookmarkModel
        {
            Id = seeded.Id, GroupId = group.Id, Title = "Título", Url = "invalida"
        }));

        Assert.Equal("https://antigo.com", Assert.Single(await _service.ListAllAsync()).Url);
    }

    // ---------- Listagem ----------

    [Fact]
    public async Task ListAllAsync_FiltraPorGrupo()
    {
        var group1 = await _db.SeedGroupAsync("G1");
        var group2 = await _db.SeedGroupAsync("G2");
        await _db.SeedBookmarkAsync(group1.Id, "A");
        await _db.SeedBookmarkAsync(group1.Id, "B");
        await _db.SeedBookmarkAsync(group2.Id, "C");

        Assert.Equal(3, (await _service.ListAllAsync()).Count);
        Assert.Equal(2, (await _service.ListAllAsync(group1.Id)).Count);
        Assert.Single(await _service.ListAllAsync(group2.Id));
    }

    // ---------- Exclusão ----------

    [Fact]
    public async Task DeleteAsync_Existente_RemoveBookmark()
    {
        var group = await _db.SeedGroupAsync();
        var seeded = await _db.SeedBookmarkAsync(group.Id);

        await _service.DeleteAsync(seeded.Id);

        Assert.Empty(await _service.ListAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_IdInexistente_LancaKeyNotFoundException()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(999));
        Assert.Contains("999", ex.Message);
    }
}
