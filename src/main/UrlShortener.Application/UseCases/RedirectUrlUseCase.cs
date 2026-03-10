using Itau.UrlShortener.Application.Dtos;
using Itau.UrlShortener.Application.Interfaces;
using Itau.UrlShortener.Domain.Entities;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.Application.UseCases;

public class RedirectUrlUseCase(
    IUrlRepository repository
) : IRedirectUrlUseCase
{
    private const string basePath = "http://localhost";
    public async Task<RedirectUrlResponse> RedirectAsync(string id)
    {
        var url = await repository.GetUrlByIdAsync(id);
        if (url is null)
            throw new InvalidOperationException("ID não encontrado");
        if (!url.Expired())
            throw new InvalidOperationException("URL expirada");
        url.Clicks++;
        await repository.UpdateUrlAsync(url);
        var urlDto = CreateDto(url);
        return urlDto;
    }

    private RedirectUrlResponse CreateDto(Url url)
        => new RedirectUrlResponse(
            url.Id,
            CreateShortUrl(url),
            url.OriginalUrl,
            url.CreatedAt,
            url.ExpiresAt
        );

    private static string CreateShortUrl(Url url)
        => $"{basePath}/{url.Id}";
}