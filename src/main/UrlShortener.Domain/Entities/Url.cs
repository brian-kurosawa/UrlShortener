using System.Text.RegularExpressions;

namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string Id { get; private set; }
    public string OriginalUrl { get; private set; }
    public string? _shortUrl { get; private set; }

    private const string urlPattern = "https?://\\w+\\.\\w+(\\.\\w+)*(/\\w*)*";
    private const string alphanumericCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int urlSize = 7;

    private static readonly Random _random = new();
    private static readonly Regex _urlPatternRegex = new(urlPattern);

    public Url(string id, string originalUrl)
    {
        SetId(id);
        SetOriginalUrlValue(originalUrl);
    }

    private void SetId(string id)
    {
        if (string.IsNullOrEmpty(id))
            GenerateId();
        else
            Id = id;
    }

    private void GenerateId()
    {
        char[] base62 = new char[urlSize];
        for (int i = 0; i < urlSize; i++)
        {
            base62[i] = alphanumericCharacters[_random.Next(alphanumericCharacters.Length)];
        }

        Id = new string(base62);
    }

    private void SetOriginalUrlValue(string originalUrl)
    {
        if (IsInvalidUrl(originalUrl))
            throw new InvalidOperationException("Formato de URL inválido");
        OriginalUrl = originalUrl;
    }

    private static bool IsInvalidUrl(string originalUrl)
        => _urlPatternRegex.Matches(originalUrl).Count == 0;
}
