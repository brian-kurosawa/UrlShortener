namespace Itau.UrlShortener.Application.Interfaces;

public interface IViewUrlUseCase
{
    Task<ViewUrlResponse> ViewUrlAsync(string id);
}