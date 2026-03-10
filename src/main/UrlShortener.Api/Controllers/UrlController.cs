using Itau.UrlShortener.Application.Dtos;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Domain.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Itau.UrlShortener.Api.Controllers;

[ApiController]
[Route("/v1/urls")]
public class UrlController(
    IShortenUrlUseCase shortenUrl
) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> ShortenUrl(UrlRequest request)
    {
        try
        {
            var result = await shortenUrl.ShortenUrlAsync(request.OriginalUrl);

            return Ok(result);
        }
        catch (UrlValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch(Exception ex)
        {
            return StatusCode(500, $"Ocorreu um erro na aplicação. {ex.Message}");
        }
    }
}