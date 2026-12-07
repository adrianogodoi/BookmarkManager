using Bookmark.WinForms.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookmarkManager.WinForms.Data;

public class GroupRepository
{
    private readonly Func<AppDbContext> _contextFactory;

    public GroupRepository(Func<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<GroupModel?> GetByIdAsync(int id)
    {
        await using var context = _contextFactory();
        return await context.Groups
                            .AsNoTracking()
                            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<GroupModel>> GetAllAsync()
    {
        await using var context = _contextFactory();
        return await context.Groups
                            .AsNoTracking()
                            .ToListAsync();
    }

    public async Task<GroupModel> AddAsync(GroupModel group)
    {
        await using var context = _contextFactory();
        await context.Groups.AddAsync(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task<GroupModel> UpdateAsync(GroupModel group)
    {
        await using var context = _contextFactory();
        context.Groups.Update(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task<bool> HasBookmarksAsync(int groupId)
    {
        await using var context = _contextFactory();
        return await context.Bookmarks.AnyAsync(b => b.GroupId == groupId);
    }

    public async Task DeleteAsync(GroupModel group)
    {
        await using var context = _contextFactory();
        context.Groups.Remove(group);
        await context.SaveChangesAsync();
    }
}