using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.Domain.Interfaces;

public interface IUrlRepository
{
    Task<Url> GetUrlAsync(string id);
    Task SaveUrlAsync(Url url);
}