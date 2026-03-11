using Itau.UrlShortener.Application.Factories;
using Microsoft.Extensions.Logging;

namespace Itau.UrlShortener.Application.UseCases;

public class ShortenUrlUseCase(
    IUrlRepository repository,
    ILogger<ShortenUrlUseCase> logger
) : IShortenUrlUseCase
{
    private const string basePath = "http://localhost";
    public async Task<ShortenUrlResponse> ShortenUrlAsync(string url)
    {
        Url? result;
        Url shortenedUrl;
        int generatingCount = 1;
        do
        {
            logger.LogInformation("Gerando um ID para URL encurtada, tentativa {0}", generatingCount);
            shortenedUrl = new Url("", url);
            result = await repository.GetUrlByIdAsync(shortenedUrl.Id);
            generatingCount++;
        } while (result is not null);
        await repository.SaveUrlAsync(shortenedUrl);

        return ShortenUrlResponseFactory.CreateResponse(shortenedUrl);
    }
}