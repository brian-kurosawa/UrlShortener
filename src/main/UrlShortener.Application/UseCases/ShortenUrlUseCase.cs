using Itau.UrlShortener.Domain.Entities;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.Application.UseCases;

public class ShortenUrlUseCase(
    IUrlRepository repository
) : IShortenUrlUseCase
{
    public async Task ShortenUrlAsync(string url)
    {
        Url? result;
        Url shortenedUrl;
        do
        {
            shortenedUrl = new Url("", url, null);
            result = await repository.GetUrlByIdAsync(shortenedUrl.Id);
        } while (result is not null);
        await repository.SaveUrlAsync(shortenedUrl);
    }
}