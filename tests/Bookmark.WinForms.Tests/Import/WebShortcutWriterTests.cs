using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Tests.Import;

public class WebShortcutWriterTests : IDisposable
{
    private readonly TempFolder _temp = new();
    private readonly string _destino;

    public WebShortcutWriterTests()
    {
        _destino = _temp.Combine("Bookmarks");
    }

    public void Dispose() => _temp.Dispose();

    private static ExportGroup Grupo(string nome, params (string Titulo, string Url)[] itens) =>
        new(nome, itens.Select(i => new ExportBookmark(i.Titulo, i.Url)).ToList());

    [Fact]
    public void Export_CriaPastasPorGrupoEArquivosUrl()
    {
        var r = WebShortcutWriter.Export(
            [Grupo("Trabalho / Projetos", ("Jira", "https://jira.example.com/"))], _destino);

        Assert.Equal(3, r.PastasCriadas); // Bookmarks, Trabalho, Projetos
        Assert.Equal(1, r.AtalhosCriados);
        Assert.Equal(_destino, r.PastaPrincipal);

        var arquivo = Path.Combine(_destino, "Trabalho", "Projetos", "Jira.url");
        Assert.Equal("[InternetShortcut]" + Environment.NewLine + "URL=https://jira.example.com/" + Environment.NewLine,
            File.ReadAllText(arquivo));
    }

    [Fact]
    public void Export_SegundaVez_NaoDuplica()
    {
        ExportGroup[] grupos = [Grupo("G", ("A", "https://a.com/"), ("B", "https://b.com/"))];
        WebShortcutWriter.Export(grupos, _destino);

        var r = WebShortcutWriter.Export(grupos, _destino);

        Assert.Equal(0, r.PastasCriadas);
        Assert.Equal(0, r.AtalhosCriados);
        Assert.Equal(2, r.Ignorados);
        Assert.Equal(2, Directory.GetFiles(Path.Combine(_destino, "G")).Length);
    }

    [Fact]
    public void Export_MesmoTituloComUrlDiferente_Numera()
    {
        var r = WebShortcutWriter.Export(
            [Grupo("G", ("Docs", "https://a.com/"), ("Docs", "https://b.com/"))], _destino);

        Assert.Equal(2, r.AtalhosCriados);
        Assert.True(File.Exists(Path.Combine(_destino, "G", "Docs.url")));
        Assert.True(File.Exists(Path.Combine(_destino, "G", "Docs (2).url")));
    }

    [Theory]
    [InlineData("Título: com/barras?*", "Título_ com_barras__.url")]
    [InlineData("CON", "_CON.url")]
    [InlineData("   ", "Sem título.url")]
    [InlineData("termina com ponto...", "termina com ponto.url")]
    public void Export_NomeInvalidoNoWindows_EAjustado(string titulo, string arquivoEsperado)
    {
        WebShortcutWriter.Export([Grupo("G", (titulo, "https://a.com/"))], _destino);

        Assert.True(File.Exists(Path.Combine(_destino, "G", arquivoEsperado)));
    }

    [Theory]
    [InlineData("ftp://files.example.com/")]
    [InlineData("javascript:alert(1)")]
    [InlineData("nao e url")]
    public void Export_UrlNaoWeb_EIgnorada(string url)
    {
        var r = WebShortcutWriter.Export([Grupo("G", ("X", url))], _destino);

        Assert.Equal(0, r.AtalhosCriados);
        Assert.Equal(1, r.Ignorados);
    }

    [Fact]
    public void Export_DepoisLeitura_PreservaGruposEUrls()
    {
        WebShortcutWriter.Export(
            [Grupo("Trabalho", ("A", "https://a.com/")), Grupo("Trabalho / Sub", ("B", "https://b.com/"))], _destino);

        var lidos = WebShortcutReader.Read(_destino);

        Assert.Contains(new ImportedBookmark("Trabalho", "A", "https://a.com/"), lidos);
        Assert.Contains(new ImportedBookmark("Trabalho / Sub", "B", "https://b.com/"), lidos);
    }
}
