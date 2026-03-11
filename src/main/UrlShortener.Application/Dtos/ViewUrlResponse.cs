using System.Text.Json.Serialization;

namespace Itau.UrlShortener.Application.Dtos;

public record ViewUrlResponse (
    [property: JsonPropertyName("data")]
    ViewUrlResponseData Data
);

public record ViewUrlResponseData (
    [property: JsonPropertyName("id")]
    string Id,

    [property: JsonPropertyName("shortUrl")]
    string ShortUrl,

    [property: JsonPropertyName("originalUrl")]
    string OriginalUrl,

    [property: JsonPropertyName("createdAt")]
    DateTime CreatedAt,

    [property: JsonPropertyName("ExpirationDate")]
    DateTime? ExpirationDate,

    [property: JsonPropertyName("clickCount")]
    int clickCount
);