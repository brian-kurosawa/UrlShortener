using Itau.UrlShortener.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Itau.UrlShortener.Application.UseCases;

public class ViewUrlUseCase(
    IUrlRepository repository,
    ILogger<ViewUrlUseCase> logger
) : IViewUrlUseCase
{
    public async Task<ViewUrlResponse> ViewUrlAsync(string id)
    {
        var url = await repository.GetUrlByIdAsync(id);

        if(url is null)
            throw new UrlValidationException($"Id encurtado não encontrado no repositório: {id}");

        return ViewUrlResponseFactory.CreateResponse(url);
    }
}