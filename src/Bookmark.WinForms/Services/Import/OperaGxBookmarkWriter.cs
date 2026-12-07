using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BookmarkManager.WinForms.Services.Import;

public record ExportBookmark(string Title, string Url);
public record ExportGroup(string Name, List<ExportBookmark> Bookmarks);
public record ExportResult(int PastasCriadas, int BookmarksExportados, int Ignorados, string Backup);

/// <summary>Lançada quando o Opera GX está aberto durante a exportação.</summary>
public class OperaGxAbertoException : Exception
{
    public OperaGxAbertoException()
        : base("Feche o Opera GX antes de exportar. Com ele aberto, o navegador sobrescreve o arquivo de favoritos.") { }
}

public static class OperaGxBookmarkWriter
{
    public const string PastaRaiz = "Bookmark Manager";

    private const string SpeedDialMetaKey = "speed_dial_root_folder_guid";

    public static ExportResult Export(IEnumerable<ExportGroup> grupos, string? path = null) =>
        Export(grupos, path, OperaGxEstaAberto);

    /// <param name="operaAberto">Verificação do navegador aberto (substituível nos testes).</param>
    internal static ExportResult Export(IEnumerable<ExportGroup> grupos, string? path, Func<bool> operaAberto)
    {
        path ??= OperaGxBookmarkReader.DefaultPath;

        if (operaAberto())
            throw new OperaGxAbertoException();

        if (!File.Exists(path))
            throw new FileNotFoundException("Arquivo de favoritos do Opera GX não encontrado.", path);

        // 1. Backup (com milissegundos para não colidir em exportações seguidas)
        var backup = CaminhoBackup(path);
        File.Copy(path, backup, overwrite: false);

        // 2. Ler o JSON
        var raiz = JsonNode.Parse(File.ReadAllText(path)) as JsonObject
            ?? throw new InvalidDataException("Formato do arquivo de favoritos não reconhecido.");

        var roots = raiz["roots"] as JsonObject
            ?? throw new InvalidDataException("Formato do arquivo de favoritos não reconhecido.");

        var barra = roots["bookmark_bar"] as JsonObject
            ?? throw new InvalidDataException("Barra de favoritos não encontrada no arquivo.");

        // 3. Maior id existente
        long proximoId = 1;
        Varrer(roots, ref proximoId);
        proximoId++;

        int pastasCriadas = 0, exportados = 0, ignorados = 0;
        JsonObject? pastaApp = null; // "Bookmark Manager", criada só se precisar

        foreach (var grupo in grupos)
        {
            var partes = grupo.Name.Split(" / ",
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // 4. Descobre a pasta de destino conforme a origem do grupo
            JsonObject pasta;
            IEnumerable<string> subPastas;

            if (partes.Length > 0 && TryResolverRaizOpera(roots, partes[0], out var raizOpera, out var ehSpeedDial))
            {
                subPastas = partes.Skip(1);

                // Itens "soltos" do Speed Dial vão para a página do Speed Dial
                pasta = ehSpeedDial && partes.Length == 1
                    ? PaginaSpeedDial(raizOpera) ?? raizOpera
                    : raizOpera;
            }
            else
            {
                pastaApp ??= ObterOuCriarPasta(barra, PastaRaiz, ref proximoId, ref pastasCriadas);

                pasta = pastaApp;
                subPastas = partes;
            }

            foreach (var parte in subPastas)
                pasta = ObterOuCriarPasta(pasta, parte, ref proximoId, ref pastasCriadas);

            // 5. Adiciona os bookmarks, sem duplicar dentro da mesma pasta
            var urlsDaPasta = Filhos(pasta)
                .OfType<JsonObject>()
                .Where(n => (string?)n["type"] == "url")
                .Select(n => (string?)n["url"])
                .Where(u => u is not null)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var bm in grupo.Bookmarks)
            {
                if (!urlsDaPasta.Add(bm.Url))
                {
                    ignorados++;
                    continue;
                }

                Filhos(pasta).Add(new JsonObject
                {
                    ["date_added"] = AgoraChromium(),
                    ["date_last_used"] = "0",
                    ["guid"] = Guid.NewGuid().ToString(),
                    ["id"] = (proximoId++).ToString(),
                    ["name"] = bm.Title,
                    ["type"] = "url",
                    ["url"] = bm.Url
                });

                exportados++;
            }
        }

        // 6. O checksum deixaria de bater; sem ele o navegador apenas recalcula
        raiz.Remove("checksum");

        // 7. Gravar de forma segura: escreve num temporário e depois substitui
        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        var temp = path + ".tmp";
        File.WriteAllText(temp, raiz.ToJsonString(opcoes));
        File.Move(temp, path, overwrite: true);

        return new ExportResult(pastasCriadas, exportados, ignorados, backup);
    }

    private static string CaminhoBackup(string path)
    {
        var baseNome = $"{path}.bookmarkmanager-{DateTime.Now:yyyyMMdd-HHmmss-fff}";
        var backup = baseNome + ".bak";

        for (var i = 2; File.Exists(backup); i++)
            backup = $"{baseNome}-{i}.bak";

        return backup;
    }

    /// <summary>
    /// Converte o nome exibido ("Speed Dial", "Barra de favoritos"...) de volta
    /// para a seção correspondente do arquivo do Opera.
    /// </summary>
    private static bool TryResolverRaizOpera(JsonObject roots, string nome,
        out JsonObject destino, out bool ehSpeedDial)
    {
        destino = null!;
        ehSpeedDial = false;

        var raiz = OperaGxBookmarkReader.Raizes
            .FirstOrDefault(r => string.Equals(r.Nome, nome, StringComparison.OrdinalIgnoreCase));

        if (raiz.Caminho is null)
            return false;

        JsonNode? no = roots;
        foreach (var parte in raiz.Caminho)
            no = (no as JsonObject)?[parte];

        if (no is not JsonObject obj)
            return false;

        destino = obj;
        ehSpeedDial = raiz.Caminho.Last() == "speedDial";
        return true;
    }

    /// <summary>A pasta interna que o Opera exibe como página do Speed Dial.</summary>
    private static JsonObject? PaginaSpeedDial(JsonObject speedDial) =>
        Filhos(speedDial)
            .OfType<JsonObject>()
            .FirstOrDefault(n => (string?)n["type"] == "folder" &&
                                 (n["meta_info"] as JsonObject)?[SpeedDialMetaKey] is not null);

    private static JsonObject ObterOuCriarPasta(JsonObject pai, string nome, ref long proximoId, ref int criadas)
    {
        var existente = Filhos(pai)
            .OfType<JsonObject>()
            .FirstOrDefault(n => (string?)n["type"] == "folder" &&
                                 string.Equals((string?)n["name"], nome, StringComparison.OrdinalIgnoreCase));

        if (existente is not null)
            return existente;

        var agora = AgoraChromium();
        var nova = new JsonObject
        {
            ["children"] = new JsonArray(),
            ["date_added"] = agora,
            ["date_last_used"] = "0",
            ["date_modified"] = agora,
            ["guid"] = Guid.NewGuid().ToString(),
            ["id"] = (proximoId++).ToString(),
            ["name"] = nome,
            ["type"] = "folder"
        };

        Filhos(pai).Add(nova);
        criadas++;
        return nova;
    }

    private static JsonArray Filhos(JsonObject pasta)
    {
        if (pasta["children"] is JsonArray filhos)
            return filhos;

        var novo = new JsonArray();
        pasta["children"] = novo;
        return novo;
    }

    private static void Varrer(JsonNode no, ref long maiorId)
    {
        if (no is JsonObject obj)
        {
            if (obj["id"] is JsonValue valorId &&
                valorId.TryGetValue<string>(out var textoId) &&
                long.TryParse(textoId, out var id) &&
                id > maiorId)
            {
                maiorId = id;
            }

            foreach (var (_, filho) in obj)
                if (filho is not null)
                    Varrer(filho, ref maiorId);
        }
        else if (no is JsonArray arr)
        {
            foreach (var filho in arr)
                if (filho is not null)
                    Varrer(filho, ref maiorId);
        }
    }

    // Chromium: microssegundos desde 01/01/1601 (UTC), como texto
    private static string AgoraChromium() =>
        ((DateTime.UtcNow - new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / 10).ToString();

    private static bool OperaGxEstaAberto()
    {
        var processos = Process.GetProcessesByName("opera");
        try
        {
            foreach (var p in processos)
            {
                try
                {
                    if (p.MainModule?.FileName?.Contains("Opera GX", StringComparison.OrdinalIgnoreCase) == true)
                        return true;
                }
                catch
                {
                    return true; // sem acesso ao processo: na dúvida, considera aberto
                }
            }
            return false;
        }
        finally
        {
            foreach (var p in processos)
                p.Dispose();
        }
    }
}