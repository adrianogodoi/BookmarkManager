using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BookmarkManager.WinForms.Data;

/// <summary>
/// Local do banco e criação/atualização do esquema via migrations.
/// </summary>
public static class DatabaseInitializer
{
    public const string DatabaseFileName = "bookmarks.db";

    /// <summary>Primeira migration: a que cria as tabelas Groups e Bookmarks.</summary>
    internal const string InitialMigrationId = "20261207130159_InitialCreate";

    /// <summary>%LocalAppData%\BookmarkManager — gravável mesmo com o app instalado em Arquivos de Programas.</summary>
    public static string DefaultDataDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookmarkManager");

    public static string DefaultDatabasePath => Path.Combine(DefaultDataDirectory, DatabaseFileName);

    /// <summary>Onde as versões antigas gravavam o banco: ao lado do executável.</summary>
    public static string LegacyDatabasePath => Path.Combine(AppContext.BaseDirectory, DatabaseFileName);

    /// <summary>
    /// Garante que a pasta do banco exista e, se ainda não houver banco nela,
    /// copia o banco da versão antiga (pasta do executável), quando existir.
    /// </summary>
    public static string PrepareDatabaseFile(string dbPath, string? legacyPath)
    {
        var pasta = Path.GetDirectoryName(Path.GetFullPath(dbPath));
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);

        if (!File.Exists(dbPath) &&
            legacyPath is not null &&
            File.Exists(legacyPath) &&
            !string.Equals(Path.GetFullPath(legacyPath), Path.GetFullPath(dbPath), StringComparison.OrdinalIgnoreCase))
        {
            // cópia (e não mover): a versão antiga continua funcionando se for aberta de novo
            File.Copy(legacyPath, dbPath);
        }

        return dbPath;
    }

    /// <summary>
    /// Cria o banco ou aplica as migrations pendentes. Bancos criados pelas versões
    /// antigas com EnsureCreated() são reconhecidos e marcados como já tendo a
    /// migration inicial, para que o Migrate() não tente recriar as tabelas.
    /// </summary>
    public static void Initialize(AppDbContext context)
    {
        BaselineLegacyDatabase(context);
        context.Database.Migrate();
    }

    private static void BaselineLegacyDatabase(AppDbContext context)
    {
        var connection = context.Database.GetDbConnection();
        var abriu = connection.State != System.Data.ConnectionState.Open;
        if (abriu)
            connection.Open();

        try
        {
            if (!TabelaExiste(connection, "Groups") || TabelaExiste(connection, "__EFMigrationsHistory"))
                return;

            using var cmd = connection.CreateCommand();
            cmd.CommandText = """
                CREATE TABLE "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );
                INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion") VALUES ($id, $versao);
                """;
            cmd.Parameters.Add(new SqliteParameter("$id", InitialMigrationId));
            cmd.Parameters.Add(new SqliteParameter("$versao", ProductInfo.GetVersion()));
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (abriu)
                connection.Close();
        }
    }

    private static bool TabelaExiste(System.Data.Common.DbConnection connection, string tabela)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $nome";
        cmd.Parameters.Add(new SqliteParameter("$nome", tabela));
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }
}
