using System.Diagnostics.CodeAnalysis;

namespace Itau.UrlShortener.Infra.Context;

[ExcludeFromCodeCoverage]
public class UrlShortenerDbContext: DbContext
{
    public DbSet<UrlDbEntityDto> Urls { get; set; }
}