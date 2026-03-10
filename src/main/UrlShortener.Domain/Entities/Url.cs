using System.Text.RegularExpressions;
using Itau.UrlShortener.Domain.Exceptions;

namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string Id { get; private set; }
    public string OriginalUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; set; }
    public int Clicks { get; set; }

    private const string validUrlPattern = "^https?://\\w+\\.\\w+(\\.\\w+)*(/\\w*)*";
    private const string validIdPattern = "^[a-zA-Z0-9]{7}$";
    private const string alphanumericCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int urlIdSize = 7;

    private static readonly Random _random = new();
    private static readonly Regex _urlPatternRegex = new(validUrlPattern);
    private static readonly Regex _idPatternRegex = new(validIdPattern);

    public Url(string id, string originalUrl, DateTime? createdAt = null)
    {
        SetId(id);
        SetOriginalUrl(originalUrl);
        CreatedAt = createdAt ?? DateTime.Now;
        ExpiresAt = DateTime.Now.AddDays(90);
    }

    public bool Expired()
        => (ExpiresAt is not null) ? ExpiresAt > DateTime.Now : true;

    private void SetId(string id)
    {
        if (string.IsNullOrEmpty(id))
            Id = GenerateId();
        else if (!IsValidId(id))
            throw new UrlValidationException("Formato de ID inválido.");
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
        => _idPatternRegex.Matches(id).Count != 0;

    private void SetOriginalUrl(string originalUrl)
    {
        if (!IsValidUrl(originalUrl))
            throw new UrlValidationException("Formato de URL inválido");
        OriginalUrl = originalUrl;
    }

    private static bool IsValidUrl(string originalUrl)
        => _urlPatternRegex.Matches(originalUrl).Count != 0;
}