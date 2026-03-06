using System.Text.RegularExpressions;

namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string OriginalUrl { get; private set; }
    public string? _shortUrl { get; private set; }

    private const string urlPattern = "https?://\\w+\\.\\w+(\\.\\w+)*(/\\w*)*";
    private const string alphanumericCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int urlSize = 7;

    private static readonly Random _random = new();
    private static readonly Regex _urlPatternRegex = new(urlPattern);

    public Url(string originalUrl)
    {
        SetOriginalUrlValue(originalUrl);
    }

    private void SetOriginalUrlValue(string originalUrl)
    {
        if (IsInvalidUrl(originalUrl))
            throw new InvalidOperationException("Formato de URL inválido");
        OriginalUrl = originalUrl;
    }

    private static bool IsInvalidUrl(string originalUrl)
        => _urlPatternRegex.Matches(originalUrl).Count == 0;

    public void Shorten()
    {
        if (!CanBeShortened())
            return;

        char[] base62 = new char[urlSize];
        for (int i = 0; i < urlSize; i++)
        {
            base62[i] = alphanumericCharacters[_random.Next(alphanumericCharacters.Length)];
        }

        _shortUrl = new string(base62);
    }

    private bool CanBeShortened()
    {
        if (!string.IsNullOrEmpty(_shortUrl))
            return false;

        if (string.IsNullOrEmpty(OriginalUrl))
            throw new InvalidOperationException("Não pode encurtar URL vazia");

        return true;
    }
}
