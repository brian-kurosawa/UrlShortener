using System.Net;
using Itau.UrlShortener.Api.Controllers;
using Itau.UrlShortener.Application.Dtos;
using Itau.UrlShortener.Application.Interfaces;
using Itau.UrlShortener.Domain.Interfaces;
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
    public async Task ShortenUrl_WhenReturningCorrectly_shouldReturn200()
    {
        var response = new UrlResponse (
            "abcdefg",
            "http://localhost/abcdefg",
            validUrl,
            DateTime.Now,
            null
        );
        var request = new UrlRequest(validUrl, null);
        _shortenUrlMock.Setup(s => s.ShortenUrlAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        var result = (OkObjectResult) await _controller.ShortenUrl(request);

        result.Should().NotBeNull();
        result.StatusCode.Should().Be((int) HttpStatusCode.OK);
    }
}