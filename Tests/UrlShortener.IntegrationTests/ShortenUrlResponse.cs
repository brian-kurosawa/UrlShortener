using Newtonsoft.Json;

namespace UrlShortener.IntegrationTests;

public record ShortenUrlResponse (
    [property: JsonProperty("data")]
    ShortenUrlResponseData Data
);

public record ShortenUrlResponseData (
    [property: JsonProperty("id")]
    string id,

    [property: JsonProperty("originalUrl")]
    string originalUrl,

    [property: JsonProperty("createdAt")]
    DateTime createdAt,

    [property: JsonProperty("expirationDate")]
    DateTime expirationDate
);