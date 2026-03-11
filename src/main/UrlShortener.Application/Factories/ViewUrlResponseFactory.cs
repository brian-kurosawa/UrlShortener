public class ViewUrlResponseFactory
{
    private const string basePath = "http://localhost";

    public static ViewUrlResponse CreateResponse(Url url)
    => new ViewUrlResponse(
        url.Id,
        CreateShortUrl(url),
        url.OriginalUrl,
        url.CreatedAt,
        url.ExpiresAt,
        url.Clicks
    );

    private static string CreateShortUrl(Url url)
        => $"{basePath}/{url.Id}";
}