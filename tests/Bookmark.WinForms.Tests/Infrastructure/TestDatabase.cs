using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Data;
using BookmarkManager.WinForms.Domain;
using Microsoft.Data.Sqlite;

namespace Bookmark.WinForms.Tests.Infrastructure;

/// <summary>
/// Cria um banco SQLite em arquivo temporário e isolado para cada teste.
/// O arquivo é removido ao final (Dispose).
/// </summary>
public sealed class TestDatabase : IDisposable
{
    public string DbPath { get; }

    public TestDatabase()
    {
        DbPath = Path.Combine(Path.GetTempPath(), $"bookmarks-test-{Guid.NewGuid():N}.db");

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public AppDbContext CreateContext() => new(DbPath);

    public GroupRepository CreateGroupRepository() => new(CreateContext);

    public BookmarkRepository CreateBookmarkRepository() => new(CreateContext);

    public async Task<GroupModel> SeedGroupAsync(string name = "Grupo", int sequence = 1)
    {
        await using var context = CreateContext();
        var group = new GroupModel { Name = name, Sequence = sequence };
        context.Groups.Add(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task<BookmarkModel> SeedBookmarkAsync(
        int groupId,
        string title = "Exemplo",
        string url = "https://example.com",
        DateTime? updatedAt = null)
    {
        await using var context = CreateContext();
        var date = updatedAt ?? DateTime.UtcNow;
        var bookmark = new BookmarkModel
        {
            GroupId = groupId,
            Title = title,
            Url = url,
            CreatedAt = date,
            UpdatedAt = date
        };
        context.Bookmarks.Add(bookmark);
        await context.SaveChangesAsync();
        return bookmark;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try
        {
            File.Delete(DbPath);
        }
        catch (IOException)
        {
            // Arquivo temporário; se ainda estiver bloqueado, o SO limpa depois.
        }
    }
}
