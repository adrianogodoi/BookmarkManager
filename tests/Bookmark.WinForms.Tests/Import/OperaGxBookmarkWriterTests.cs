using System.Text.Json.Nodes;
using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Tests.Import;

public class OperaGxBookmarkWriterTests : IDisposable
{
    private static readonly Func<bool> OperaFechado = () => false;

    private readonly TempFolder _temp = new();
    private readonly string _path;

    public OperaGxBookmarkWriterTests()
    {
        _path = _temp.WriteFile("Bookmarks", OperaGxSample.Json);
    }

    public void Dispose() => _temp.Dispose();

    private static ExportGroup Grupo(string nome, params (string Titulo, string Url)[] itens) =>
        new(nome, itens.Select(i => new ExportBookmark(i.Titulo, i.Url)).ToList());

    private JsonObject LerArquivo() => (JsonObject)JsonNode.Parse(File.ReadAllText(_path))!;

    private static JsonArray Filhos(JsonNode pasta) => (JsonArray)pasta["children"]!;

    private static JsonObject Pasta(JsonNode pai, string nome) =>
        Filhos(pai).OfType<JsonObject>().Single(n => (string?)n["type"] == "folder" && (string?)n["name"] == nome);

    [Fact]
    public void Export_OperaAberto_LancaExcecaoENaoAlteraArquivo()
    {
        Assert.Throws<OperaGxAbertoException>(() =>
            OperaGxBookmarkWriter.Export([Grupo("Trabalho", ("A", "https://a.com/"))], _path, () => true));

        Assert.Equal(OperaGxSample.Json, File.ReadAllText(_path));
        Assert.Single(Directory.GetFiles(_temp.Path)); // nenhum backup criado
    }

    [Fact]
    public void Export_ArquivoInexistente_LancaFileNotFoundException()
    {
        Assert.Throws<FileNotFoundException>(() =>
            OperaGxBookmarkWriter.Export([], _temp.Combine("nao-existe"), OperaFechado));
    }

    [Fact]
    public void Export_CriaBackupComConteudoOriginal()
    {
        var r = OperaGxBookmarkWriter.Export([Grupo("Trabalho", ("A", "https://a.com/"))], _path, OperaFechado);

        Assert.True(File.Exists(r.Backup));
        Assert.Equal(OperaGxSample.Json, File.ReadAllText(r.Backup));
    }

    [Fact]
    public void Export_ExportacoesSeguidas_CriamBackupsDiferentes()
    {
        var r1 = OperaGxBookmarkWriter.Export([Grupo("G", ("A", "https://a.com/"))], _path, OperaFechado);
        var r2 = OperaGxBookmarkWriter.Export([Grupo("G", ("B", "https://b.com/"))], _path, OperaFechado);

        Assert.NotEqual(r1.Backup, r2.Backup);
    }

    [Fact]
    public void Export_GrupoComum_VaiParaPastaBookmarkManagerNaBarra()
    {
        var r = OperaGxBookmarkWriter.Export(
            [Grupo("Trabalho / Projetos", ("Jira", "https://jira.example.com/"), ("Wiki", "https://wiki.example.com/"))],
            _path, OperaFechado);

        Assert.Equal(3, r.PastasCriadas); // Bookmark Manager, Trabalho, Projetos
        Assert.Equal(2, r.BookmarksExportados);
        Assert.Equal(0, r.Ignorados);

        var barra = LerArquivo()["roots"]!["bookmark_bar"]!;
        var projetos = Pasta(Pasta(Pasta(barra, OperaGxBookmarkWriter.PastaRaiz), "Trabalho"), "Projetos");

        Assert.Equal(["Jira", "Wiki"], Filhos(projetos).Select(n => (string?)n!["name"]));
        Assert.All(Filhos(projetos), n => Assert.Equal("url", (string?)n!["type"]));
    }

    [Fact]
    public void Export_RemoveChecksumEGeraIdsUnicosMaioresQueOsExistentes()
    {
        OperaGxBookmarkWriter.Export(
            [Grupo("Trabalho", ("A", "https://a.com/"), ("B", "https://b.com/"))], _path, OperaFechado);

        var raiz = LerArquivo();
        Assert.False(raiz.ContainsKey("checksum"));

        var ids = TodosOsIds(raiz).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());

        var novos = ids.Where(id => id > OperaGxSample.MaiorId).ToList();
        Assert.Equal(4, novos.Count); // Bookmark Manager, Trabalho, A, B
    }

    [Fact]
    public void Export_SegundaVez_NaoDuplica()
    {
        ExportGroup[] grupos = [Grupo("Trabalho", ("A", "https://a.com/"), ("B", "https://b.com/"))];
        OperaGxBookmarkWriter.Export(grupos, _path, OperaFechado);

        var r = OperaGxBookmarkWriter.Export(grupos, _path, OperaFechado);

        Assert.Equal(0, r.PastasCriadas);
        Assert.Equal(0, r.BookmarksExportados);
        Assert.Equal(2, r.Ignorados);
    }

    [Fact]
    public void Export_GrupoSpeedDial_VaiParaPaginaDoSpeedDial()
    {
        var r = OperaGxBookmarkWriter.Export([Grupo("Speed Dial", ("Novo", "https://novo.example.com/"))], _path, OperaFechado);

        Assert.Equal(0, r.PastasCriadas);
        var pagina = Pasta(LerArquivo()["roots"]!["custom_root"]!["speedDial"]!, "Página");
        Assert.Contains(Filhos(pagina), n => (string?)n!["url"] == "https://novo.example.com/");
    }

    [Fact]
    public void Export_UrlQueJaExisteNaPastaDeOrigem_EIgnorada()
    {
        // "Barra de favoritos" é a própria barra, onde o Google já está
        var r = OperaGxBookmarkWriter.Export([Grupo("Barra de favoritos", ("Google", "https://google.com/"))], _path, OperaFechado);

        Assert.Equal(1, r.Ignorados);
        Assert.Equal(0, r.BookmarksExportados);
    }

    [Fact]
    public async Task Export_DepoisLeitura_PreservaGrupos()
    {
        OperaGxBookmarkWriter.Export(
            [Grupo("Trabalho", ("A", "https://a.com/")), Grupo("Trabalho / Sub", ("B", "https://b.com/"))],
            _path, OperaFechado);

        var lidos = await OperaGxBookmarkReader.ReadAsync(_path);

        Assert.Contains(new ImportedBookmark("Trabalho", "A", "https://a.com/"), lidos);
        Assert.Contains(new ImportedBookmark("Trabalho / Sub", "B", "https://b.com/"), lidos);
    }

    private static IEnumerable<long> TodosOsIds(JsonNode? no)
    {
        if (no is JsonObject obj)
        {
            if (obj["id"] is JsonValue v && v.TryGetValue<string>(out var s) && long.TryParse(s, out var id))
                yield return id;

            foreach (var (_, filho) in obj)
                foreach (var x in TodosOsIds(filho))
                    yield return x;
        }
        else if (no is JsonArray arr)
        {
            foreach (var filho in arr)
                foreach (var x in TodosOsIds(filho))
                    yield return x;
        }
    }
}
