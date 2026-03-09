using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.Domain.Interfaces;

public interface IRedirectUrlUseCase
{
    Task<Url> RedirectAsync(string id);
}