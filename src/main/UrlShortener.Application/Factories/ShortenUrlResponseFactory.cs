namespace Itau.UrlShortener.Application.Factories;

public class ShortenUrlResponseFactory
{
    private const string basePath = "http://localhost";

    public static ShortenUrlResponse CreateResponse(Url url)
    => new ShortenUrlResponse(
        url.Id,
        CreateShortUrl(url),
        url.OriginalUrl,
        url.CreatedAt,
        url.ExpiresAt
    );

    private static string CreateShortUrl(Url url)
        => $"{basePath}/{url.Id}";
}