using Itau.UrlShortener.Application.Factories;
using Itau.UrlShortener.Domain.Exceptions;

namespace Itau.UrlShortener.Application.UseCases;

public class RedirectUrlUseCase(
    IUrlRepository repository
) : IRedirectUrlUseCase
{
    public async Task<UrlResponse> RedirectAsync(string id)
    {
        var url = await repository.GetUrlByIdAsync(id);
        if (url is null)
            throw new UrlValidationException("ID não encontrado");
        if (!url.Expired())
            throw new UrlValidationException("URL expirada");
        url.Clicks++;
        await repository.UpdateUrlAsync(url);
        return UrlResponseFactory.CreateResponse(url);
    }
}