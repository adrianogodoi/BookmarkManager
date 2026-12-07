using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookmarkManager.WinForms.Data;

public class AppDbContext : DbContext
{
    private readonly string _dbPath;

    public AppDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    public DbSet<BookmarkModel> Bookmarks => Set<BookmarkModel>();
    public DbSet<GroupModel> Groups => Set<GroupModel>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GroupModel>(entity =>
        {
            entity.ToTable("Groups");

            entity.HasKey(b => b.Id);

            entity.Property(b => b.Id)
                  .ValueGeneratedOnAdd();

            entity.Property(b => b.Name)
                  .IsRequired()
                  .HasMaxLength(80);

            entity.Property(b => b.Sequence)
                  .IsRequired();

        });

        modelBuilder.Entity<BookmarkModel>(entity =>
        {
            entity.ToTable("Bookmarks");

            entity.HasKey(b => b.Id);

            entity.Property(b => b.Id)
                  .ValueGeneratedOnAdd();

            entity.Property(b => b.GroupId)
                   .IsRequired();

            entity.Property(b => b.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(b => b.Url)
                  .IsRequired()
                  .HasMaxLength(1000);

            entity.Property(b => b.Description)
                  .HasMaxLength(1000);

            entity.Property(b => b.CreatedAt)
                  .IsRequired();

            entity.Property(b => b.UpdatedAt)
                  .IsRequired();

            entity.HasOne(b => b.Group)            // um Bookmark tem um Group
                   .WithMany(g => g.Bookmarks)      // um Group tem muitos Bookmarks
                   .HasForeignKey(b => b.GroupId)   // pela coluna GroupId
                   .OnDelete(DeleteBehavior.Restrict);
        });
    }
}