namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string? OriginalUrl { get; set; }
    public string? _shortUrl { get; private set; }

    private const string alfanumericCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int urlSize = 7;
    private static readonly Random _random = new();

    public void Shorten()
    {
        if (!CanBeShortened())
            return;

        char[] base62 = new char[urlSize];
        for (int i = 0; i < urlSize; i++)
        {
            base62[i] = alfanumericCharacters[_random.Next(alfanumericCharacters.Length)];
        }

        _shortUrl = new string(base62);
    }

    private bool CanBeShortened()
    {
        if (!string.IsNullOrEmpty(_shortUrl))
            return false;

        if (string.IsNullOrEmpty(OriginalUrl))
            throw new InvalidOperationException("Não pode encurtar URLs sem a presença de uma URL original válida");

        return true;
    }
}
