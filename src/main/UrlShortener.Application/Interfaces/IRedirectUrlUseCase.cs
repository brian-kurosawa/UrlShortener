namespace Itau.UrlShortener.Application.Interfaces;

public interface IRedirectUrlUseCase
{
    Task<UrlResponse> RedirectAsync(string id);
}