using Microsoft.EntityFrameworkCore.Design;

namespace BookmarkManager.WinForms.Data;

/// <summary>
/// Usado apenas pelas ferramentas do EF Core (dotnet ef) em tempo de design.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "bookmarks.db");
        return new AppDbContext(dbPath);
    }
}
