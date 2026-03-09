namespace Itau.UrlShortener.Domain.Interfaces;

public interface IShortenUrlUseCase
{
    Task ShortenUrlAsync(string url);
}