namespace Itau.UrlShortener.Domain.Interfaces;

public interface IShortenUrlUseCase
{
    Task<UrlResponse> ShortenUrlAsync(string url);
}