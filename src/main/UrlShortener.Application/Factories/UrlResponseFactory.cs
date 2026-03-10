namespace Itau.UrlShortener.Application.Factories;

public class UrlResponseFactory
{
    private const string basePath = "http://localhost";

    public static UrlResponse CreateResponse(Url url)
    => new UrlResponse(
        url.Id,
        CreateShortUrl(url),
        url.OriginalUrl,
        url.CreatedAt,
        url.ExpiresAt
    );

    private static string CreateShortUrl(Url url)
        => $"{basePath}/{url.Id}";
}