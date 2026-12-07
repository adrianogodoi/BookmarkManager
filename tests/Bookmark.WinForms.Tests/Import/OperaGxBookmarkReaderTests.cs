using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Tests.Import;

public class OperaGxBookmarkReaderTests : IDisposable
{
    private readonly TempFolder _temp = new();

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task ReadAsync_ArquivoInexistente_LancaFileNotFoundException()
    {
        var path = _temp.Combine("nao-existe");

        var ex = await Assert.ThrowsAsync<FileNotFoundException>(() => OperaGxBookmarkReader.ReadAsync(path));
        Assert.Equal(path, ex.FileName);
    }

    [Fact]
    public async Task ReadAsync_LeSecoesEPastasComoGrupos()
    {
        var path = _temp.WriteFile("Bookmarks", OperaGxSample.Json);

        var itens = await OperaGxBookmarkReader.ReadAsync(path);

        Assert.Equal(
        [
            new ImportedBookmark("Barra de favoritos", "Google", "https://google.com/"),
            new ImportedBookmark("Dev", "GitHub", "https://github.com/"),
            new ImportedBookmark("Dev / Docs", "https://learn.microsoft.com/", "https://learn.microsoft.com/"),
            new ImportedBookmark("Barra de favoritos", "FTP", "ftp://files.example.com/"),
            new ImportedBookmark("Speed Dial", "YouTube", "https://youtube.com/"),
        ], itens);
    }

    [Fact]
    public async Task ReadAsync_IgnoraLixeira()
    {
        var path = _temp.WriteFile("Bookmarks", OperaGxSample.Json);

        var itens = await OperaGxBookmarkReader.ReadAsync(path);

        Assert.DoesNotContain(itens, i => i.Url.Contains("lixo"));
    }

    [Fact]
    public async Task ReadAsync_PastaDaExportacaoNaoEntraNoNomeDoGrupo()
    {
        var path = _temp.WriteFile("Bookmarks", """
            { "roots": { "bookmark_bar": { "type": "folder", "children": [
              { "type": "folder", "name": "Bookmark Manager", "children": [
                { "type": "folder", "name": "Estudos", "children": [
                  { "type": "url", "name": "Curso", "url": "https://curso.example.com/" }
                ] }
              ] }
            ] } } }
            """);

        var item = Assert.Single(await OperaGxBookmarkReader.ReadAsync(path));

        Assert.Equal("Estudos", item.GroupName);
    }

    [Fact]
    public async Task ReadAsync_SemRoots_RetornaListaVazia()
    {
        var path = _temp.WriteFile("Bookmarks", """{ "version": 1 }""");

        Assert.Empty(await OperaGxBookmarkReader.ReadAsync(path));
    }
}
