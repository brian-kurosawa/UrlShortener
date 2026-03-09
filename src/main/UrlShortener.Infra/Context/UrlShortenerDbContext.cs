using System.Diagnostics.CodeAnalysis;

namespace Itau.UrlShortener.Infra.Context;

[ExcludeFromCodeCoverage]
public class UrlShortenerDbContext : DbContext
{
    public DbSet<UrlDatabaseEntity> _urls { get; set; }

    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UrlDatabaseEntity>(e =>
        {
            e.ToTable("Url");
            e.HasKey(k => k.Id);
        });
    }
}