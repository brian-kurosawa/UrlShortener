using System.Text.RegularExpressions;

namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string Id { get; private set; }
    public string OriginalUrl { get; private set; }
    public string? _shortUrl { get; private set; }

    private const string validUrlPattern = "^https?://\\w+\\.\\w+(\\.\\w+)*(/\\w*)*";
    private const string alphanumericCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int urlIdSize = 7;

    private static readonly Random _random = new();
    private static readonly Regex _urlPatternRegex = new(validUrlPattern);

    public Url(string id, string originalUrl)
    {
        SetId(id);
        SetOriginalUrl(originalUrl);
    }

    private void SetId(string id)
    {
        if (string.IsNullOrEmpty(id))
            Id = GenerateId();
        else if (!IsValidId(id))
            throw new InvalidOperationException($"ID deve ter exatamente {urlIdSize} caracteres.");
        else
            Id = id;
    }

    private string GenerateId()
    {
        char[] base62 = new char[urlIdSize];
        for (int i = 0; i < urlIdSize; i++)
        {
            base62[i] = alphanumericCharacters[_random.Next(alphanumericCharacters.Length)];
        }

        return new string(base62);
    }

    private static bool IsValidId(string id)
        => id.Length == urlIdSize;

    private void SetOriginalUrl(string originalUrl)
    {
        if (IsInvalidUrl(originalUrl))
            throw new InvalidOperationException("Formato de URL inválido");
        OriginalUrl = originalUrl;
    }

    private static bool IsInvalidUrl(string originalUrl)
        => _urlPatternRegex.Matches(originalUrl).Count == 0;
}
