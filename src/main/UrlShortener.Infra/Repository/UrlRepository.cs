using Itau.UrlShortener.Domain.Interfaces;
using Itau.UrlShortener.Infra.Context;

namespace Itau.UrlShortener.Infra.Repository;

public class UrlRepository(
    UrlShortenerDbContext context
)
: IUrlRepository
{
    public async Task<Url?> GetUrlByIdAsync(string id)
    {
        var entity = await context.Set<UrlDatabaseEntity>()
            .SingleOrDefaultAsync(u => u.Id == id);

        if (entity is null)
            return null;

        var domain = CreateDomain(entity);

        return domain;
    }

    private Url CreateDomain(UrlDatabaseEntity entity)
    {
        var url = new Url(entity.Id, entity.OriginalUrl, entity.CreatedAt);
        url.ExpiresAt = entity.ExpiresAt;
        url.Clicks = entity.Clicks;
        return url;
    }

    public async Task SaveUrlAsync(Url url)
    {
        var entity = CreateEntity(url);
        context.Set<UrlDatabaseEntity>().Add(entity);
        await context.SaveChangesAsync();
    }

    private static UrlDatabaseEntity CreateEntity(Url url)
        => new UrlDatabaseEntity
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
            CreatedAt = url.CreatedAt,
            ExpiresAt = url.ExpiresAt,
            Clicks = url.Clicks
        };
}