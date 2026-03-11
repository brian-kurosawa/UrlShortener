public class ViewUrlResponseFactory
{
    private const string basePath = "http://localhost";

    public static ViewUrlResponse CreateResponse(Url url)
        => new(CreateResponseData(url));

    private static ViewUrlResponseData CreateResponseData(Url url)
        => new ViewUrlResponseData(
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