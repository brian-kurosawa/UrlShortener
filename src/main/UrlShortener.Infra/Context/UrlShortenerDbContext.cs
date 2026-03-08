using System.Diagnostics.CodeAnalysis;

namespace Itau.UrlShortener.Infra.Context;

[ExcludeFromCodeCoverage]
public class UrlShortenerDbContext : DbContext
{
    private DbSet<UrlDbEntityDto> _urls;

    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UrlDbEntityDto>(e =>
        {
            e.ToTable("Url");
            e.HasKey(k => k.Id);
        });
    }
}