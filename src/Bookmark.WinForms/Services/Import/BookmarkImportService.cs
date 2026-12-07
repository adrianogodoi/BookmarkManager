using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace BookmarkManager.WinForms.Services.Import;

public record ImportResult(int GruposCriados, int BookmarksImportados, int Ignorados);

public class BookmarkImportService
{
    private const int MaxGroupName = 80;
    private const int MaxTitle = 200;
    private const int MaxUrl = 1000;

    private readonly GroupService _groupService;
    private readonly BookmarkService _bookmarkService;

    public BookmarkImportService(GroupService groupService, BookmarkService bookmarkService)
    {
        _groupService = groupService;
        _bookmarkService = bookmarkService;
    }


    public async Task<ImportResult> ImportShortcutsAsync(string pasta)
    {
        // leitura de .lnk usa COM; roda fora da thread da tela
        var itens = await Task.Run(() => WebShortcutReader.Read(pasta));
        return await ImportShortcutAsync(itens, "Importado de atalho");
    }

    public async Task<ImportResult> ImportOperaGxAsync(string? path = null)
    {
        var importados = await OperaGxBookmarkReader.ReadAsync(path);

        // Grupos existentes (por nome, sem diferenciar maiúsculas)
        var grupos = (await _groupService.ListAllAsync())
            .ToDictionary(g => g.Name, g => g.Id, StringComparer.OrdinalIgnoreCase);

        var proximaSequence = grupos.Count == 0
            ? 1
            : (await _groupService.ListAllAsync()).Max(g => g.Sequence) + 1;

        // URLs já cadastradas, para não duplicar
        var urlsExistentes = (await _bookmarkService.ListAllAsync())
            .Select(b => b.Url)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int gruposCriados = 0, bookmarksImportados = 0, ignorados = 0;

        foreach (var bm in importados)
        {
            var url = bm.Url.Trim();

            if (!EhHttp(url) || url.Length > MaxUrl || !urlsExistentes.Add(url))
            {
                ignorados++;
                continue;
            }

            var nomeGrupo = Cortar(bm.GroupName, MaxGroupName);

            if (!grupos.TryGetValue(nomeGrupo, out var groupId))
            {
                var novoGrupo = await _groupService.SaveAsync(0, nomeGrupo, proximaSequence++);
                groupId = novoGrupo.Id;
                grupos[nomeGrupo] = groupId;
                gruposCriados++;
            }

            var bookmarkOpera = new BookmarkModel
            {
                Id = 0,
                GroupId = groupId,
                Title = Cortar(bm.Title, MaxTitle),
                Url = url,
                Description = "Importado do Opera GX"
            };

            await _bookmarkService.SaveAsync(bookmarkOpera);

            bookmarksImportados++;
        }

        return new ImportResult(gruposCriados, bookmarksImportados, ignorados);
    }

    private async Task<ImportResult> ImportShortcutAsync(IEnumerable<ImportedBookmark> itens, string descricao)
    {
        var listaGrupos = await _groupService.ListAllAsync();

        var grupos = listaGrupos
            .GroupBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

        var proximaSequence = listaGrupos.Count == 0 ? 1 : listaGrupos.Max(g => g.Sequence) + 1;

        var urlsExistentes = (await _bookmarkService.ListAllAsync())
            .Select(b => b.Url)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int gruposCriados = 0, importados = 0, ignorados = 0;

        foreach (var bm in itens)
        {
            var url = bm.Url.Trim();

            if (!EhHttp(url) || url.Length > MaxUrl || !urlsExistentes.Add(url))
            {
                ignorados++;
                continue;
            }

            var nomeGrupo = Cortar(bm.GroupName, MaxGroupName);

            if (!grupos.TryGetValue(nomeGrupo, out var groupId))
            {
                var novoGrupo = await _groupService.SaveAsync(0, nomeGrupo, proximaSequence++);
                groupId = novoGrupo.Id;
                grupos[nomeGrupo] = groupId;
                gruposCriados++;
            }

            var bookmarkFromShortcut = new BookmarkModel
            {
                Id = 0,
                GroupId = groupId,
                Title = Cortar(bm.Title, MaxTitle),
                Url = url,
                Description = "Importado do Opera GX"
            };

            await _bookmarkService.SaveAsync(bookmarkFromShortcut);

            importados++;
        }

        return new ImportResult(gruposCriados, importados, ignorados);
    }

    private static bool EhHttp(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private static string Cortar(string texto, int max) =>
        texto.Length <= max ? texto : texto[..max];
}