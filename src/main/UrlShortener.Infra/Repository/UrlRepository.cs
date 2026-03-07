using Itau.UrlShortener.Domain.Interfaces;
using Itau.UrlShortener.Infra.Context;

namespace Itau.UrlShortener.Infra.Repository;

public class UrlRepository(
    UrlShortenerDbContext context
)
: IUrlRepository
{
    public async Task<Url> GetUrlAsync(string id)
    {
        var entity = await context.Set<UrlDbEntityDto>()
            .SingleOrDefaultAsync(u => u.Id == id);

        var domain = CreateDomain(entity);
    }

    private Url CreateDomain(UrlDbEntityDto entity)
        => new Url(entity.Id, entity.OriginalUrl);

    public async Task SaveUrlAsync(Url url)
    {
        var entity = CreateEntity(url);
        context.Urls.Add(entity);
        await context.SaveChangesAsync();
    }

    private static UrlDbEntityDto CreateEntity(Url url)
        => new UrlDbEntityDto
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
        };
}