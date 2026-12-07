using System.Text.RegularExpressions;

namespace BookmarkManager.WinForms.Services.Import;

public static class WebShortcutReader
{
    // Primeiro http(s)://... nos argumentos de um .lnk (aceita também --app=https://...)
    private static readonly Regex UrlNosArgumentos =
        new(@"https?://[^\s""]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static List<ImportedBookmark> Read(string pasta)
    {
        if (!Directory.Exists(pasta))
            throw new DirectoryNotFoundException($"Pasta não encontrada: {pasta}");

        var nomeRaiz = new DirectoryInfo(pasta).Name;
        var resultado = new List<ImportedBookmark>();

        var arquivos = Directory.EnumerateFiles(pasta, "*.*", new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true
        });

        foreach (var arquivo in arquivos)
        {
            var extensao = Path.GetExtension(arquivo).ToLowerInvariant();

            var url = extensao switch
            {
                ".url" => LerUrl(arquivo),
                ".lnk" => LerLnk(arquivo),
                _ => null
            };

            if (url is null || !EhPaginaWeb(url))
                continue;

            resultado.Add(new ImportedBookmark(
                NomeDoGrupo(pasta, arquivo, nomeRaiz),
                Path.GetFileNameWithoutExtension(arquivo),
                url));
        }

        return resultado;
    }

    /// <summary>.url: arquivo INI com a linha "URL=..." na seção [InternetShortcut].</summary>
    private static string? LerUrl(string arquivo)
    {
        try
        {
            var naSecao = false;
            foreach (var linha in File.ReadLines(arquivo))
            {
                var l = linha.Trim();

                if (l.StartsWith('['))
                    naSecao = l.Equals("[InternetShortcut]", StringComparison.OrdinalIgnoreCase);
                else if (naSecao && l.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))
                    return l[4..].Trim();
            }
        }
        catch
        {
            // arquivo ilegível: ignora
        }
        return null;
    }

    /// <summary>.lnk: só conta se tiver uma URL http(s) no destino ou nos argumentos.</summary>
    private static string? LerLnk(string arquivo)
    {
        try
        {
            var tipoShell = Type.GetTypeFromProgID("WScript.Shell");
            if (tipoShell is null)
                return null;

            dynamic shell = Activator.CreateInstance(tipoShell)!;
            try
            {
                dynamic atalho = shell.CreateShortcut(arquivo);
                string destino = atalho.TargetPath ?? "";
                string argumentos = atalho.Arguments ?? "";

                if (EhPaginaWeb(destino))
                    return destino;

                var match = UrlNosArgumentos.Match(argumentos);
                return match.Success ? match.Value : null;
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
            }
        }
        catch
        {
            return null;
        }
    }

    private static bool EhPaginaWeb(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    /// <summary>Subpasta relativa à pasta escolhida; se estiver na raiz, o nome da própria pasta.</summary>
    private static string NomeDoGrupo(string pastaRaiz, string arquivo, string nomeRaiz)
    {
        var relativo = Path.GetRelativePath(pastaRaiz, Path.GetDirectoryName(arquivo)!);

        return relativo == "."
            ? nomeRaiz
            : relativo.Replace(Path.DirectorySeparatorChar.ToString(), " / ");
    }
}