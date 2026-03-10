using Itau.UrlShortener.Application.Factories;

namespace Itau.UrlShortener.Application.UseCases;

public class ShortenUrlUseCase(
    IUrlRepository repository
) : IShortenUrlUseCase
{
    private const string basePath = "http://localhost";
    public async Task<UrlResponse> ShortenUrlAsync(string url)
    {
        Url? result;
        Url shortenedUrl;
        do
        {
            shortenedUrl = new Url("", url, null);
            result = await repository.GetUrlByIdAsync(shortenedUrl.Id);
        } while (result is not null);
        await repository.SaveUrlAsync(shortenedUrl);

        return UrlResponseFactory.CreateResponse(shortenedUrl);
    }
}