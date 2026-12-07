using Microsoft.EntityFrameworkCore.Design;

namespace BookmarkManager.WinForms.Data;

/// <summary>
/// Usado apenas pelas ferramentas do EF Core (dotnet ef) em tempo de design.
/// Aponta para o mesmo banco usado pelo aplicativo (%LocalAppData%\BookmarkManager).
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var dbPath = DatabaseInitializer.PrepareDatabaseFile(DatabaseInitializer.DefaultDatabasePath, legacyPath: null);
        return new AppDbContext(dbPath);
    }
}
