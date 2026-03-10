namespace Itau.UrlShortener.Application.Interfaces;

public interface IRedirectUrlUseCase
{
    Task<string> RedirectAsync(string id);
}