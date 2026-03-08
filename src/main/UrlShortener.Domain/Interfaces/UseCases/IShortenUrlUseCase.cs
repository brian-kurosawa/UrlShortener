using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.Domain.Interfaces;

public interface IShortenUrlUseCase
{
    Task ShortenUrlAsync(string url);
}