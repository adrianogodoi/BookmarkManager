using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Tests.Import;

public class BookmarkImportServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly TempFolder _temp = new();
    private readonly GroupService _groupService;
    private readonly BookmarkService _bookmarkService;
    private readonly BookmarkImportService _service;

    public BookmarkImportServiceTests()
    {
        _groupService = new GroupService(_db.CreateGroupRepository());
        _bookmarkService = new BookmarkService(_db.CreateBookmarkRepository());
        _service = new BookmarkImportService(_groupService, _bookmarkService);
    }

    public void Dispose()
    {
        _db.Dispose();
        _temp.Dispose();
    }

    private string ArquivoOpera(string json = OperaGxSample.Json) => _temp.WriteFile("Bookmarks", json);

    // ---------- Opera GX ----------

    [Fact]
    public async Task ImportOperaGxAsync_CriaGruposEBookmarks()
    {
        var r = await _service.ImportOperaGxAsync(ArquivoOpera());

        Assert.Equal(4, r.GruposCriados);       // Barra de favoritos, Dev, Dev / Docs, Speed Dial
        Assert.Equal(4, r.BookmarksImportados); // Google, GitHub, Learn, YouTube
        Assert.Equal(1, r.Ignorados);           // ftp://

        var grupos = await _groupService.ListAllAsync();
        Assert.Equal(["Barra de favoritos", "Dev", "Dev / Docs", "Speed Dial"],
            grupos.OrderBy(g => g.Sequence).Select(g => g.Name));

        var bookmarks = await _bookmarkService.ListAllAsync();
        Assert.All(bookmarks, b => Assert.Equal("Importado do Opera GX", b.Description));
        Assert.Contains(bookmarks, b => b.Title == "https://learn.microsoft.com/"); // item sem nome
    }

    [Fact]
    public async Task ImportOperaGxAsync_SegundaVez_IgnoraTudo()
    {
        var path = ArquivoOpera();
        await _service.ImportOperaGxAsync(path);

        var r = await _service.ImportOperaGxAsync(path);

        Assert.Equal(0, r.GruposCriados);
        Assert.Equal(0, r.BookmarksImportados);
        Assert.Equal(5, r.Ignorados);
    }

    [Fact]
    public async Task ImportOperaGxAsync_ReaproveitaGrupoExistenteSemDiferenciarMaiusculas()
    {
        var existente = await _db.SeedGroupAsync("DEV", 10);

        var r = await _service.ImportOperaGxAsync(ArquivoOpera());

        Assert.Equal(3, r.GruposCriados);
        var github = (await _bookmarkService.ListAllAsync()).Single(b => b.Title == "GitHub");
        Assert.Equal(existente.Id, github.GroupId);
    }

    [Fact]
    public async Task ImportOperaGxAsync_GruposComNomesRepetidosNoBanco_NaoFalha()
    {
        // antes da correção, ToDictionary lançava ArgumentException aqui
        await _db.SeedGroupAsync("Dev", 1);
        await _db.SeedGroupAsync("dev", 2);

        var r = await _service.ImportOperaGxAsync(ArquivoOpera());

        Assert.Equal(4, r.BookmarksImportados);
    }

    [Fact]
    public async Task ImportOperaGxAsync_NovosGruposVaoParaOFimDaSequencia()
    {
        await _db.SeedGroupAsync("Existente", 7);

        await _service.ImportOperaGxAsync(ArquivoOpera());

        var novos = (await _groupService.ListAllAsync()).Where(g => g.Name != "Existente");
        Assert.All(novos, g => Assert.True(g.Sequence > 7));
    }

    [Fact]
    public async Task ImportOperaGxAsync_UrlJaCadastrada_EIgnorada()
    {
        var grupo = await _db.SeedGroupAsync("Qualquer");
        await _db.SeedBookmarkAsync(grupo.Id, "Google", "HTTPS://GOOGLE.COM/");

        var r = await _service.ImportOperaGxAsync(ArquivoOpera());

        Assert.Equal(3, r.BookmarksImportados);
        Assert.Equal(2, r.Ignorados);
    }

    [Fact]
    public async Task ImportOperaGxAsync_TituloENomeDeGrupoLongos_SaoCortados()
    {
        var titulo = new string('t', 300);
        var grupo = new string('g', 120);
        var path = ArquivoOpera($$"""
            { "roots": { "bookmark_bar": { "type": "folder", "children": [
              { "type": "folder", "name": "{{grupo}}", "children": [
                { "type": "url", "name": "{{titulo}}", "url": "https://longo.example.com/" }
              ] }
            ] } } }
            """);

        await _service.ImportOperaGxAsync(path);

        var bm = Assert.Single(await _bookmarkService.ListAllAsync());
        Assert.Equal(200, bm.Title.Length);
        Assert.Equal(80, bm.Group.Name.Length);
    }

    // ---------- Atalhos ----------

    [Fact]
    public async Task ImportShortcutsAsync_ImportaComDescricaoDeAtalho()
    {
        _temp.WriteFile(@"Favoritos\Google.url", "[InternetShortcut]\r\nURL=https://google.com/\r\n");
        _temp.WriteFile(@"Favoritos\Dev\GitHub.url", "[InternetShortcut]\r\nURL=https://github.com/\r\n");

        var r = await _service.ImportShortcutsAsync(_temp.Combine("Favoritos"));

        Assert.Equal(2, r.GruposCriados);
        Assert.Equal(2, r.BookmarksImportados);

        var bookmarks = await _bookmarkService.ListAllAsync();
        Assert.All(bookmarks, b => Assert.Equal("Importado de atalho", b.Description));
        Assert.Equal("Favoritos", bookmarks.Single(b => b.Title == "Google").Group.Name);
        Assert.Equal("Dev", bookmarks.Single(b => b.Title == "GitHub").Group.Name);
    }

    [Fact]
    public async Task ImportShortcutsAsync_UrlRepetidaEmDoisArquivos_ImportaUmaVez()
    {
        _temp.WriteFile(@"Favoritos\A.url", "[InternetShortcut]\r\nURL=https://mesmo.example.com/\r\n");
        _temp.WriteFile(@"Favoritos\B.url", "[InternetShortcut]\r\nURL=https://mesmo.example.com/\r\n");

        var r = await _service.ImportShortcutsAsync(_temp.Combine("Favoritos"));

        Assert.Equal(1, r.BookmarksImportados);
        Assert.Equal(1, r.Ignorados);
    }
}
