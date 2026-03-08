using System.Diagnostics.CodeAnalysis;

namespace Itau.UrlShortener.Infra.Context;

[ExcludeFromCodeCoverage]
public class UrlShortenerDbContext: DbContext
{
    private DbSet<UrlDbEntityDto> _urls;
}