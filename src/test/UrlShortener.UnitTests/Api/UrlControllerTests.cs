using System.Net;
using Itau.UrlShortener.Api.Controllers;
using Itau.UrlShortener.Application.Dtos;
using Itau.UrlShortener.Application.Interfaces;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Itau.UrlShortener.UnitTests.Api;

public class UrlControllerTests
{
    private readonly Mock<IShortenUrlUseCase> _shortenUrlMock = new();
    private readonly Mock<IRedirectUrlUseCase> _redirectMock = new();
    private readonly UrlController _controller;

    private const string validUrl = "https://www.itau.com.br";

    public UrlControllerTests()
    {
        _controller = new(_shortenUrlMock.Object, _redirectMock.Object);
    }

    [Fact]
    public async Task ShortenUrlAsync_WhenReturningCorrectly_shouldReturn200()
    {
        var response = new ShortenUrlResponse(
            "abcdefg",
            "http://localhost/abcdefg",
            validUrl,
            DateTime.Now,
            null
        );
        UrlRequest request = CreateUrlRequest();
        _shortenUrlMock.Setup(s => s.ShortenUrlAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        var result = (ObjectResult)await _controller.ShortenUrlAsync(request);

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int)HttpStatusCode.OK);
    }

    [Fact]
    public async Task ShortenUrlAsync_WhenDomainException_ShouldReturnBadRequest()
    {
        _shortenUrlMock.Setup(s => s.ShortenUrlAsync(It.IsAny<string>()))
            .ThrowsAsync(new UrlValidationException());

        var result = (ObjectResult) await _controller.ShortenUrlAsync(CreateUrlRequest());

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShortenUrlAsync_WhenException_ShouldReturnInternalServerError()
    {
        _shortenUrlMock.Setup(s => s.ShortenUrlAsync(It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("error"));

        var result = (ObjectResult) await _controller.ShortenUrlAsync(CreateUrlRequest());

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task RedirectUrlAsync_ShouldReturn302()
    {
        string id = "abcdefg";
        _redirectMock.Setup(r => r.RedirectAsync(id))
            .ReturnsAsync(validUrl);

        var result = (RedirectResult) await _controller.RedirectUrlAsync(id);

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task RedirectUrlAsync_WhenValidationException_ShouldReturnBadRequest()
    {
        string id = "abcdefg";
        _redirectMock.Setup(r => r.RedirectAsync(id))
            .ThrowsAsync(new UrlValidationException());

        var result = (ObjectResult) await _controller.RedirectUrlAsync(id);

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RedirectUrlAsync_WhenGenericException_ShouldReturnInternalServerError()
    {
        string id = "abcdefg";
        _redirectMock.Setup(r => r.RedirectAsync(id))
            .ThrowsAsync(new InvalidOperationException("Error"));

        var result = (ObjectResult) await _controller.RedirectUrlAsync(id);

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
    }

    private static UrlRequest CreateUrlRequest()
        => new UrlRequest(validUrl, null);
}