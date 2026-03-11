using Itau.UrlShortener.Application.Dtos;
using Itau.UrlShortener.Application.Interfaces;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Domain.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Itau.UrlShortener.Api.Controllers;

[ApiController]
public class UrlController(
    IShortenUrlUseCase shortenUrl,
    IRedirectUrlUseCase redirectUrl,
    IViewUrlUseCase viewUrl
) : ControllerBase
{
    [HttpPost("/v1/urls")]
    public async Task<IActionResult> ShortenUrlAsync(UrlRequest request)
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
        catch (Exception ex)
        {
            return StatusCode(500, $"Ocorreu um erro na aplicação. {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    public async Task<IActionResult> RedirectUrlAsync(string id)
    {
        try
        {
            var url = await redirectUrl.RedirectAsync(id);

            return Redirect(url);
        }
        catch (UrlValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Ocorreu um erro ao comunicar-se com o servidor: {ex.Message}");
        }
    }

    [HttpGet("/v1/urls/{id}")]
    public async Task<IActionResult> ViewUrlAsync(string id)
    {
        try
        {
            var url = await viewUrl.ViewUrlAsync(id);

            return Ok(url);
        }
        catch (UrlValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch(Exception ex)
        {
            return StatusCode(500, $"Ocorreu um erro ineesperado: {ex.Message}");
        }
    }
}