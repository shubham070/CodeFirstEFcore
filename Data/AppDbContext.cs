using Microsoft.EntityFrameworkCore;
using CodeFirstEFcore.Models;

namespace CodeFirstEFcore.Data;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Set the default schema for all entities
        modelBuilder.HasDefaultSchema("bookstore");
    }

    // Configuration is provided by the host via DI. Keep OnConfiguring empty
    // so the provider must be configured by the caller (AddDbContext).
}
