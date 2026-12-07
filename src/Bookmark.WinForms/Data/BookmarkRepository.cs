using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookmarkManager.WinForms.Data;

public class BookmarkRepository
{
    private readonly Func<AppDbContext> _contextFactory;

    public BookmarkRepository(Func<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<BookmarkModel?> GetByIdAsync(int id)
    {
        await using var context = _contextFactory();
        return await context.Bookmarks
                            .AsNoTracking()
                            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<BookmarkModel>> GetAllAsync(int? groupId = null)
    {
        await using var context = _contextFactory();

        IQueryable<BookmarkModel> query = context.Bookmarks
             .AsNoTracking()
             .Include(b => b.Group);

        if (groupId.HasValue)
            query = query.Where(b => b.GroupId == groupId.Value);

        // mais recentes primeiro; empate desfeito pelo título
        return await query
            .OrderByDescending(b => b.UpdatedAt)
            .ThenBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<BookmarkModel> AddAsync(BookmarkModel bookmark)
    {
        await using var context = _contextFactory();
        await context.Bookmarks.AddAsync(bookmark);
        await context.SaveChangesAsync();
        return bookmark;
    }

    public async Task<BookmarkModel> UpdateAsync(BookmarkModel bookmark)
    {
        await using var context = _contextFactory();
        context.Bookmarks.Update(bookmark);
        await context.SaveChangesAsync();
        return bookmark;
    }

    public async Task DeleteAsync(BookmarkModel bookmark)
    {
        await using var context = _contextFactory();
        context.Bookmarks.Remove(bookmark);
        await context.SaveChangesAsync();
    }
}