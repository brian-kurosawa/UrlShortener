using System.Text.Json.Serialization;

namespace Itau.UrlShortener.Application.Dtos;

public record RedirectUrlResponse(
    [property: JsonPropertyName("id")]
    string Id,

    [property: JsonPropertyName("shortUrl")]
    string ShortUrl,

    [property: JsonPropertyName("originalUrl")]
    string OriginalUrl,

    [property: JsonPropertyName("createdAt")]
    DateTime CreatedAt,

    [property: JsonPropertyName("ExpirationDate")]
    DateTime? ExpirationDate
);