using BookmarkManager.WinForms.Data;
using BookmarkManager.WinForms.Forms;
using BookmarkManager.WinForms.Services;

namespace BookmarkManager.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dbPath = DatabaseInitializer.PrepareDatabaseFile(
            DatabaseInitializer.DefaultDatabasePath,
            DatabaseInitializer.LegacyDatabasePath);

        AppDbContext CreateContext() => new AppDbContext(dbPath);

        try
        {
            using var initialContext = CreateContext();
            DatabaseInitializer.Initialize(initialContext);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Não foi possível abrir o banco de dados:\n{dbPath}\n\n{ex.Message}",
                "Bookmark Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var groupRepository = new GroupRepository(CreateContext);
        var bookmarkRepository = new BookmarkRepository(CreateContext);

        var groupService = new GroupService(groupRepository);
        var bookmarkService = new BookmarkService(bookmarkRepository);

        Application.SetColorMode(SystemColorMode.System);

        Application.Run(new MainForm(groupService, bookmarkService));
    }
}