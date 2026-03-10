using Itau.UrlShortener.Application.Dtos;

namespace Itau.UrlShortener.Application.Interfaces;

public interface IRedirectUrlUseCase
{
    Task<RedirectUrlResponse> RedirectAsync(string id);
}