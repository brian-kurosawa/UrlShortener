namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string? OriginalUrl { get; set; }
    public string? ShortUrl { get; set; }

    private const string caracteresAlfanumericos = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int tamanhoUrl = 7;

    public string ObterUrlEncurtada()
    {
        if (!string.IsNullOrEmpty(ShortUrl))
            return ShortUrl;

        var random = new Random();
        char[] valorBase62 = new char[tamanhoUrl];
        for(int i = 0; i < tamanhoUrl; i++)
        {
            valorBase62[i] = caracteresAlfanumericos[random.Next(caracteresAlfanumericos.Length)];
        }

        return valorBase62.ToString()!;
    }
}
