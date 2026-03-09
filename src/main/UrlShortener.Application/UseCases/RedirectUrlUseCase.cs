using System.Collections.Generic;
using Itau.UrlShortener.Domain.Entities;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.Application.UseCases;

public class RedirectUrlUseCase(
    IUrlRepository repository
) : IRedirectUrlUseCase
{
    public async Task<Url> RedirectAsync(string id)
    {
        var url = await repository.GetUrlByIdAsync(id);
        if (url is null)
            throw new InvalidOperationException("ID não encontrado");
        if (url.ExpiresAt < DateTime.Now)
            throw new InvalidOperationException("URL expirada");
        url.Clicks++;
        await repository.SaveUrlAsync(url);
        return url;
    }
}
