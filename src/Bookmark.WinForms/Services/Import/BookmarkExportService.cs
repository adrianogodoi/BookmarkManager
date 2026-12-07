using BookmarkManager.WinForms.Services;

namespace BookmarkManager.WinForms.Services.Import;

public class BookmarkExportService
{
    private readonly GroupService _groupService;
    private readonly BookmarkService _bookmarkService;

    public BookmarkExportService(GroupService groupService, BookmarkService bookmarkService)
    {
        _groupService = groupService;
        _bookmarkService = bookmarkService;
    }

    public async Task<ExportResult> ExportOperaGxAsync(string? path = null)
    {
        var grupos = await _groupService.ListAllAsync();
        var bookmarks = await _bookmarkService.ListAllAsync();

        var exportar = grupos
            .OrderBy(g => g.Sequence)
            .Select(g => new ExportGroup(
                g.Name,
                bookmarks
                    .Where(b => b.GroupId == g.Id)
                    .OrderBy(b => b.Title)
                    .Select(b => new ExportBookmark(b.Title, b.Url))
                    .ToList()))
            .Where(g => g.Bookmarks.Count > 0)
            .ToList();

        // gravação de arquivo é síncrona; roda fora da thread da tela
        return await Task.Run(() => OperaGxBookmarkWriter.Export(exportar, path));
    }

    public async Task<ShortcutExportResult> ExportShortcutsAsync(string? pastaPrincipal = null)
    {
        var grupos = await _groupService.ListAllAsync();
        var bookmarks = await _bookmarkService.ListAllAsync();

        var exportar = grupos
            .OrderBy(g => g.Sequence)
            .Select(g => new ExportGroup(
                g.Name,
                bookmarks
                    .Where(b => b.GroupId == g.Id)
                    .OrderBy(b => b.Title)
                    .Select(b => new ExportBookmark(b.Title, b.Url))
                    .ToList()))
            .Where(g => g.Bookmarks.Count > 0)
            .ToList();

        // criação de arquivos é síncrona; roda fora da thread da tela
        return await Task.Run(() => WebShortcutWriter.Export(exportar, pastaPrincipal));
    }
}