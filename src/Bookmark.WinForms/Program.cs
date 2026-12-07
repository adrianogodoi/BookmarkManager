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

        var dbPath = Path.Combine(AppContext.BaseDirectory, "bookmarks.db");

        AppDbContext CreateContext() => new AppDbContext(dbPath);

        using (var initialContext = CreateContext())
        {
            initialContext.Database.EnsureCreated();
        }

        var groupRepository = new GroupRepository(CreateContext);
        var bookmarkRepository = new BookmarkRepository(CreateContext);

        var groupService = new GroupService(groupRepository);
        var bookmarkService = new BookmarkService(bookmarkRepository);

        Application.SetColorMode(SystemColorMode.System);

        Application.Run(new MainForm(groupService,bookmarkService));
    }
}