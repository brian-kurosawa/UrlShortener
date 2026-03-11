namespace UrlShortener.IntegrationTests;

public record ShortenUrlResponse (
    string id,
    string originalUrl,
    DateTime createdAt,
    DateTime expirationDate
);