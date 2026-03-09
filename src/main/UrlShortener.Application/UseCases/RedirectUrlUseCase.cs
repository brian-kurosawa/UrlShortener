using System.Collections.Generic;
using Itau.UrlShortener.Domain.Entities;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.Application.UseCases;

public class RedirectUrlUseCase  (
    IUrlRepository repository
): IRedirectUrlUseCase
{
    public async Task<Url> RedirectAsync(string id)
    {
        var result = await repository.GetUrlByIdAsync(id);
        if(result is null)
            throw new InvalidOperationException("ID não encontrado");
        return result;
    }
}
