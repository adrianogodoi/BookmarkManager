using System.Text;

namespace BookmarkManager.WinForms.Services.Import;

public record ShortcutExportResult(int PastasCriadas, int AtalhosCriados, int Ignorados, string PastaPrincipal);

public static class WebShortcutWriter
{
    public const string PastaPrincipal = "Bookmarks";
    private const int MaxNomeArquivo = 100;

    private static readonly HashSet<string> NomesReservados = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    public static string PastaPadrao =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), PastaPrincipal);

    public static ShortcutExportResult Export(IEnumerable<ExportGroup> grupos, string? pastaPrincipal = null)
    {
        pastaPrincipal ??= PastaPadrao;

        int pastasCriadas = 0, criados = 0, ignorados = 0;

        if (!Directory.Exists(pastaPrincipal))
        {
            Directory.CreateDirectory(pastaPrincipal);
            pastasCriadas++;
        }

        foreach (var grupo in grupos)
        {
            // "Windows / Drivers" => Bookmark Manager\Windows\Drivers
            var pastaGrupo = pastaPrincipal;
            foreach (var parte in grupo.Name.Split(" / ",
                         StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                pastaGrupo = Path.Combine(pastaGrupo, NomeSeguro(parte));
                if (!Directory.Exists(pastaGrupo))
                {
                    Directory.CreateDirectory(pastaGrupo);
                    pastasCriadas++;
                }
            }

            foreach (var bm in grupo.Bookmarks)
            {
                if (!Uri.TryCreate(bm.Url, UriKind.Absolute, out var uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    ignorados++;
                    continue;
                }

                var url = uri.AbsoluteUri;
                var arquivo = CaminhoDisponivel(pastaGrupo, NomeSeguro(bm.Title), url, out var jaExiste);

                if (jaExiste)
                {
                    ignorados++;
                    continue;
                }

                var conteudo = new StringBuilder()
                    .AppendLine("[InternetShortcut]")
                    .AppendLine($"URL={url}")
                    .ToString();

                File.WriteAllText(arquivo, conteudo, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                criados++;
            }
        }

        return new ShortcutExportResult(pastasCriadas, criados, ignorados, pastaPrincipal);
    }

    /// <summary>
    /// Devolve um caminho livre para o atalho. Se já existir um arquivo com o mesmo nome
    /// e a mesma URL, sinaliza "jaExiste"; se a URL for outra, numera: "Nome (2).url".
    /// </summary>
    private static string CaminhoDisponivel(string pasta, string nome, string url, out bool jaExiste)
    {
        jaExiste = false;

        for (var i = 1; ; i++)
        {
            var nomeFinal = i == 1 ? nome : $"{nome} ({i})";
            var caminho = Path.Combine(pasta, nomeFinal + ".url");

            if (!File.Exists(caminho))
                return caminho;

            if (string.Equals(LerUrl(caminho), url, StringComparison.OrdinalIgnoreCase))
            {
                jaExiste = true;
                return caminho;
            }
        }
    }

    private static string? LerUrl(string arquivo)
    {
        try
        {
            return File.ReadLines(arquivo)
                .Select(l => l.Trim())
                .FirstOrDefault(l => l.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))?[4..];
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Transforma um texto em nome de arquivo/pasta válido no Windows.</summary>
    private static string NomeSeguro(string texto)
    {
        var invalidos = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder(texto.Length);

        foreach (var c in texto.Trim())
            sb.Append(invalidos.Contains(c) ? '_' : c);

        var nome = sb.ToString().Trim().TrimEnd('.', ' ');

        if (nome.Length > MaxNomeArquivo)
            nome = nome[..MaxNomeArquivo].TrimEnd('.', ' ');

        if (string.IsNullOrWhiteSpace(nome))
            nome = "Sem título";

        if (NomesReservados.Contains(nome))
            nome = "_" + nome;

        return nome;
    }
}