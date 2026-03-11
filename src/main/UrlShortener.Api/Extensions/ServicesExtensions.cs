using Itau.UrlShortener.Application.Interfaces;
using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Domain.Interfaces;
using Itau.UrlShortener.Infra.Repository;

namespace Itau.UrlShortener.Api.Extensions;

public static class ServicesExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IShortenUrlUseCase, ShortenUrlUseCase>();
        services.AddScoped<IRedirectUrlUseCase, RedirectUrlUseCase>();
        services.AddScoped<IViewUrlUseCase, ViewUrlUseCase>();
        services.AddScoped<IUrlRepository, UrlRepository>();
        return services;
    }
}