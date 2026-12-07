namespace Bookmark.WinForms.Tests.Infrastructure;

/// <summary>
/// Pasta temporária e isolada para cada teste. É apagada (com o conteúdo) no Dispose.
/// </summary>
public sealed class TempFolder : IDisposable
{
    public string Path { get; }

    public TempFolder()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"bookmarks-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path);
    }

    public string Combine(params string[] partes) =>
        System.IO.Path.Combine([Path, .. partes]);

    /// <summary>Grava um arquivo (criando as subpastas) e devolve o caminho completo.</summary>
    public string WriteFile(string relativo, string conteudo)
    {
        var caminho = Combine(relativo);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(caminho)!);
        File.WriteAllText(caminho, conteudo);
        return caminho;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Path, recursive: true);
        }
        catch (IOException)
        {
            // pasta temporária; se algo ainda estiver bloqueado, o SO limpa depois
        }
    }
}
