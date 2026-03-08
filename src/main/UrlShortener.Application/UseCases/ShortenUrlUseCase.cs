using Itau.UrlShortener.Domain.Entities;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.Application.UseCases;

public class ShortenUrlUseCase (
    IUrlRepository repository
): IShortenUrlUseCase
{
    public async Task ShortenUrlAsync(string url)
    {
        var shortenedUrl = new Url("", url, null);

        await repository.GetUrlByIdAsync(shortenedUrl.Id);

        await repository.SaveUrlAsync(shortenedUrl);
    }
}