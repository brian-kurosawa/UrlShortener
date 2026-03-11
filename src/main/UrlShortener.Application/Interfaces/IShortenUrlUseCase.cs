namespace Itau.UrlShortener.Domain.Interfaces;

public interface IShortenUrlUseCase
{
    Task<ShortenUrlResponse> ShortenUrlAsync(string url);
}