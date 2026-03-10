using System.Text.Json.Serialization;

namespace Itau.UrlShortener.Application.Dtos;

public record UrlRequest (
    [property: JsonPropertyName("originalUrl")]
    string OriginalUrl,

    [property: JsonPropertyName("expirationDate")]
    DateTime? ExpirationDate
);