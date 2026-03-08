namespace Itau.UrlShortener.Infra.Entities;

public class UrlDatabaseEntity
{
    public required string Id { get; set; }
    public required string OriginalUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int Clicks { get; set; }
}