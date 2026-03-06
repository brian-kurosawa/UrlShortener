namespace Itau.UrlShortener.Domain.Entities;

public class Url
{
    public string? OriginalUrl { get; set; }
    public string? _shortUrl { get; private set; }

    private const string caracteresAlfanumericos = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int tamanhoUrl = 7;
    private static readonly Random _random = new();

    public void EncurtarUrl()
    {
        if (!CondicoesParaEncurtamentoSaoValidas())
            return;

        char[] valorBase62 = new char[tamanhoUrl];
        for (int i = 0; i < tamanhoUrl; i++)
        {
            valorBase62[i] = caracteresAlfanumericos[_random.Next(caracteresAlfanumericos.Length)];
        }

        _shortUrl = valorBase62.ToString();
    }

    private bool CondicoesParaEncurtamentoSaoValidas()
    {
        if (!string.IsNullOrEmpty(_shortUrl))
            return false;

        if (string.IsNullOrEmpty(OriginalUrl))
            throw new InvalidOperationException("Não pode encurtar URLs sem a presença de uma URL original válida");

        return true;
    }
}
