namespace Itau.UrlShortener.Application.Factories;

public class ShortenUrlResponseFactory
{
    private const string basePath = "http://localhost";

    public static ShortenUrlResponse CreateResponse(Url url)
        => new (CreateResponseData(url));

    private static ShortenUrlResponseData CreateResponseData(Url url)
    => new ShortenUrlResponseData(
        url.Id,
        CreateShortUrl(url),
        url.OriginalUrl,
        url.CreatedAt,
        url.ExpiresAt
    );

    private static string CreateShortUrl(Url url)
        => $"{basePath}/{url.Id}";
}