using Itau.UrlShortener.Domain.Interfaces;
using Itau.UrlShortener.Infra.Context;
using Microsoft.Extensions.Logging;

namespace Itau.UrlShortener.Infra.Repository;

public class UrlRepository(
    UrlShortenerDbContext context,
    ILogger<UrlRepository> logger
)
: IUrlRepository
{
    public async Task<Url?> GetUrlByIdAsync(string id)
    {
        var entity = await context.Set<UrlDatabaseEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id);

        if (entity is null)
        {
            logger.LogInformation($"Id {id} não encontrado no banco de dados.");
            return null;
        }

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
        logger.LogInformation("URL salva no banco de dados com sucesso");
    }

    public async Task UpdateUrlAsync(Url url)
    {
        var databaseEntity = context.Set<UrlDatabaseEntity>()
            .SingleOrDefault(e => e.Id == url.Id);
        if(databaseEntity is null)
            throw new InvalidOperationException("Não é possível atualizar entidades não existentes");
        var UpdatedEntity = CreateEntity(url);
        context.Set<UrlDatabaseEntity>().Entry(databaseEntity)
            .CurrentValues.SetValues(UpdatedEntity);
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