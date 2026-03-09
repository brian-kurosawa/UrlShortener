using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.Domain.Interfaces;

public interface IUrlRepository
{
    Task<Url?> GetUrlByIdAsync(string id);
    Task SaveUrlAsync(Url url);
    Task UpdateUrlAsync(Url url);
}