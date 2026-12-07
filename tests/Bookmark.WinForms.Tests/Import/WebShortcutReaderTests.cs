using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Tests.Import;

public class WebShortcutReaderTests : IDisposable
{
    private readonly TempFolder _temp = new();

    public void Dispose() => _temp.Dispose();

    private static string Url(string url) => $"[InternetShortcut]\r\nURL={url}\r\n";

    [Fact]
    public void Read_PastaInexistente_LancaDirectoryNotFoundException()
    {
        Assert.Throws<DirectoryNotFoundException>(() => WebShortcutReader.Read(_temp.Combine("nao-existe")));
    }

    [Fact]
    public void Read_UsaNomeDoArquivoComoTituloESubpastaComoGrupo()
    {
        var raiz = _temp.Combine("Favoritos");
        _temp.WriteFile(@"Favoritos\Google.url", Url("https://google.com/"));
        _temp.WriteFile(@"Favoritos\Dev\GitHub.url", Url("https://github.com/"));
        _temp.WriteFile(@"Favoritos\Dev\Docs\Learn.url", Url("https://learn.microsoft.com/"));

        var itens = WebShortcutReader.Read(raiz).OrderBy(i => i.Title).ToList();

        Assert.Equal(
        [
            new ImportedBookmark("Dev", "GitHub", "https://github.com/"),
            new ImportedBookmark("Favoritos", "Google", "https://google.com/"),
            new ImportedBookmark("Dev / Docs", "Learn", "https://learn.microsoft.com/"),
        ], itens);
    }

    [Fact]
    public void Read_IgnoraUrlsQueNaoSaoWebEArquivosDeOutrosTipos()
    {
        var raiz = _temp.Combine("Favoritos");
        _temp.WriteFile(@"Favoritos\Ftp.url", Url("ftp://files.example.com/"));
        _temp.WriteFile(@"Favoritos\Local.url", Url("file:///C:/temp/a.txt"));
        _temp.WriteFile(@"Favoritos\Nota.txt", "URL=https://nao.example.com/");
        _temp.WriteFile(@"Favoritos\Valido.url", Url("https://ok.example.com/"));

        var item = Assert.Single(WebShortcutReader.Read(raiz));

        Assert.Equal("Valido", item.Title);
    }

    [Fact]
    public void Read_SoAceitaUrlDaSecaoInternetShortcut()
    {
        var raiz = _temp.Combine("Favoritos");
        _temp.WriteFile(@"Favoritos\OutraSecao.url", "[Outra]\r\nURL=https://errado.example.com/\r\n");
        _temp.WriteFile(@"Favoritos\Misto.url",
            "[DEFAULT]\r\nBASEURL=https://base.example.com/\r\n[InternetShortcut]\r\nIconIndex=0\r\nURL=https://certo.example.com/\r\n");

        var item = Assert.Single(WebShortcutReader.Read(raiz));

        Assert.Equal("https://certo.example.com/", item.Url);
    }
}
