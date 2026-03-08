using Itau.UrlShortener.Domain.Interfaces;
using Itau.UrlShortener.Infra.Context;

namespace Itau.UrlShortener.Infra.Repository;

public class UrlRepository(
    UrlShortenerDbContext context
)
: IUrlRepository
{
    public async Task<Url> GetUrlByIdAsync(string id)
    {
        var entity = await context.Set<UrlDbEntityDto>()
            .SingleOrDefaultAsync(u => u.Id == id);

        if (entity is null)
            throw new KeyNotFoundException($"O ID {id} não existe no banco de dados.");

        var domain = CreateDomain(entity);

        return domain;
    }

    private Url CreateDomain(UrlDbEntityDto entity)
        => new Url(entity.Id, entity.OriginalUrl, entity.CreatedAt);

    public async Task SaveUrlAsync(Url url)
    {
        var entity = CreateEntity(url);
        context.Set<UrlDbEntityDto>().Add(entity);
        await context.SaveChangesAsync();
    }

    private static UrlDbEntityDto CreateEntity(Url url)
        => new UrlDbEntityDto
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
        };
}