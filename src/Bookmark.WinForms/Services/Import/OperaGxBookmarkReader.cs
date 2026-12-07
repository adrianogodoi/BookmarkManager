using System.Text.Json;

namespace BookmarkManager.WinForms.Services.Import;

public record ImportedBookmark(string GroupName, string Title, string Url);

public static class OperaGxBookmarkReader
{
    // Seções que viram grupos (nome técnico -> nome exibido)
    internal static readonly (string[] Caminho, string Nome)[] Raizes =
    {
        (new[] { "bookmark_bar" },             "Barra de favoritos"),
        (new[] { "other" },                    "Outros favoritos"),
        (new[] { "synced" },                   "Favoritos sincronizados"),
        (new[] { "custom_root", "speedDial" }, "Speed Dial"),
        (new[] { "custom_root", "unsorted" },  "Não classificados"),
        (new[] { "custom_root", "userRoot" },  "Meus favoritos"),
        // "trash" e "pinboard" ficam de fora de propósito
    };

    private const string SpeedDialMetaKey = "speed_dial_root_folder_guid";

    public static string DefaultPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Opera Software", "Opera GX Stable", "Default", "Bookmarks");

    public static async Task<List<ImportedBookmark>> ReadAsync(string? path = null)
    {
        path ??= DefaultPath;

        if (!File.Exists(path))
            throw new FileNotFoundException("Arquivo de favoritos do Opera GX não encontrado.", path);

        // FileShare.ReadWrite: permite ler mesmo com o Opera aberto
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var doc = await JsonDocument.ParseAsync(stream);

        var resultado = new List<ImportedBookmark>();

        if (!doc.RootElement.TryGetProperty("roots", out var roots))
            return resultado;

        foreach (var (caminho, nome) in Raizes)
        {
            if (TryGetPath(roots, caminho, out var raiz))
                LerPasta(raiz, nome, caminhoPasta: null, resultado);
        }

        return resultado;
    }

    /// <param name="nomeRaiz">Nome da seção ("Barra de favoritos", "Speed Dial"...).</param>
    /// <param name="caminhoPasta">Caminho das pastas dentro da seção; null = direto na seção.</param>
    private static void LerPasta(JsonElement pasta, string nomeRaiz, string? caminhoPasta,
        List<ImportedBookmark> resultado)
    {
        if (!pasta.TryGetProperty("children", out var filhos) || filhos.ValueKind != JsonValueKind.Array)
            return;

        foreach (var item in filhos.EnumerateArray())
        {
            var tipo = item.TryGetProperty("type", out var t) ? t.GetString() : null;
            var nome = item.TryGetProperty("name", out var n) ? n.GetString()?.Trim() : null;

            if (tipo == "folder")
            {
                // Pastas "transparentes" não entram no nome do grupo
                var subCaminho = string.IsNullOrWhiteSpace(nome) || EhPastaTransparente(item, nome, caminhoPasta)
                    ? caminhoPasta
                    : caminhoPasta is null ? nome : $"{caminhoPasta} / {nome}";

                LerPasta(item, nomeRaiz, subCaminho, resultado);
            }
            else if (tipo == "url" && item.TryGetProperty("url", out var u))
            {
                var url = u.GetString();
                if (string.IsNullOrWhiteSpace(url))
                    continue;

                resultado.Add(new ImportedBookmark(
                    caminhoPasta ?? nomeRaiz,   // pasta onde está; se estiver solto, a seção
                    string.IsNullOrWhiteSpace(nome) ? url : nome,
                    url));
            }
        }
    }

    /// <summary>
    /// "Bookmark Manager" (pasta da exportação) e a página do Speed Dial
    /// não viram parte do nome do grupo.
    /// </summary>
    private static bool EhPastaTransparente(JsonElement pasta, string nome, string? caminhoPasta)
    {
        if (caminhoPasta is null &&
            string.Equals(nome, OperaGxBookmarkWriter.PastaRaiz, StringComparison.OrdinalIgnoreCase))
            return true;

        return pasta.TryGetProperty("meta_info", out var meta) &&
               meta.ValueKind == JsonValueKind.Object &&
               meta.TryGetProperty(SpeedDialMetaKey, out _);
    }

    private static bool TryGetPath(JsonElement origem, string[] caminho, out JsonElement destino)
    {
        destino = origem;
        foreach (var parte in caminho)
        {
            if (destino.ValueKind != JsonValueKind.Object || !destino.TryGetProperty(parte, out destino))
                return false;
        }
        return true;
    }
}