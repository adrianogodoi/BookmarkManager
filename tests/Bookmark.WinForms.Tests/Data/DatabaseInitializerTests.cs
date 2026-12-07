using Bookmark.WinForms.Domain;
using Bookmark.WinForms.Tests.Infrastructure;
using BookmarkManager.WinForms.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bookmark.WinForms.Tests.Data;

public class DatabaseInitializerTests : IDisposable
{
    private readonly TempFolder _temp = new();

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        _temp.Dispose();
    }

    private static List<string> MigrationsAplicadas(string dbPath)
    {
        using var context = new AppDbContext(dbPath);
        return context.Database.GetAppliedMigrations().ToList();
    }

    // ---------- Initialize ----------

    [Fact]
    public async Task Initialize_BancoNovo_CriaTabelasERegistraMigrations()
    {
        var dbPath = _temp.Combine("novo.db");

        using (var context = new AppDbContext(dbPath))
            DatabaseInitializer.Initialize(context);

        Assert.Contains(DatabaseInitializer.InitialMigrationId, MigrationsAplicadas(dbPath));

        await using var ctx = new AppDbContext(dbPath);
        ctx.Groups.Add(new GroupModel { Name = "G", Sequence = 1 });
        await ctx.SaveChangesAsync();
        Assert.Equal(1, await ctx.Groups.CountAsync());
    }

    [Fact]
    public async Task Initialize_BancoCriadoComEnsureCreated_MantemDadosEPassaAUsarMigrations()
    {
        var dbPath = _temp.Combine("legado.db");

        // como as versões antigas do app criavam o banco
        await using (var legado = new AppDbContext(dbPath))
        {
            legado.Database.EnsureCreated();
            legado.Groups.Add(new GroupModel { Name = "Antigo", Sequence = 1 });
            await legado.SaveChangesAsync();
        }

        using (var context = new AppDbContext(dbPath))
            DatabaseInitializer.Initialize(context); // não pode tentar recriar as tabelas

        Assert.Contains(DatabaseInitializer.InitialMigrationId, MigrationsAplicadas(dbPath));

        await using var ctx = new AppDbContext(dbPath);
        Assert.Equal("Antigo", (await ctx.Groups.SingleAsync()).Name);
        Assert.Empty(await ctx.Database.GetPendingMigrationsAsync());
    }

    [Fact]
    public void Initialize_ChamadoDuasVezes_NaoFalha()
    {
        var dbPath = _temp.Combine("duas-vezes.db");

        using (var context = new AppDbContext(dbPath))
            DatabaseInitializer.Initialize(context);

        using (var context = new AppDbContext(dbPath))
            DatabaseInitializer.Initialize(context);

        Assert.Contains(DatabaseInitializer.InitialMigrationId, MigrationsAplicadas(dbPath));
    }

    // ---------- PrepareDatabaseFile ----------

    [Fact]
    public void PrepareDatabaseFile_CriaPastaDoBanco()
    {
        var dbPath = _temp.Combine("sub", "pasta", "bookmarks.db");

        var resultado = DatabaseInitializer.PrepareDatabaseFile(dbPath, legacyPath: null);

        Assert.Equal(dbPath, resultado);
        Assert.True(Directory.Exists(Path.GetDirectoryName(dbPath)));
    }

    [Fact]
    public void PrepareDatabaseFile_SemBancoNovo_CopiaBancoAntigo()
    {
        var antigo = _temp.WriteFile(@"app\bookmarks.db", "conteudo-antigo");
        var novo = _temp.Combine("dados", "bookmarks.db");

        DatabaseInitializer.PrepareDatabaseFile(novo, antigo);

        Assert.Equal("conteudo-antigo", File.ReadAllText(novo));
        Assert.True(File.Exists(antigo)); // copia, não move
    }

    [Fact]
    public void PrepareDatabaseFile_ComBancoNovo_NaoSobrescreve()
    {
        var antigo = _temp.WriteFile(@"app\bookmarks.db", "conteudo-antigo");
        var novo = _temp.WriteFile(@"dados\bookmarks.db", "conteudo-novo");

        DatabaseInitializer.PrepareDatabaseFile(novo, antigo);

        Assert.Equal("conteudo-novo", File.ReadAllText(novo));
    }
}
