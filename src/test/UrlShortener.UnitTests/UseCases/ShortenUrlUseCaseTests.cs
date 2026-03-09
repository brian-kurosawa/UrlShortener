using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Domain.Interfaces;

namespace Itau.UrlShortener.UnitTests.UseCases;

public class ShortenUrlUseCaseTests
{
    private readonly Mock<IUrlRepository> _repositoryMock = new();
    private readonly ShortenUrlUseCase _useCase;

    private const string validUrl = "https://www.itau.com.br";

    public ShortenUrlUseCaseTests()
    {
        _useCase = new(_repositoryMock.Object);
    }

    [Fact]
    public async Task ShortenUrlAsync_ShouldRunCorrectly()
    {
        await _useCase.ShortenUrlAsync(validUrl);

        _repositoryMock.Verify(r => r.GetUrlByIdAsync(It.IsAny<string>()), Times.AtLeastOnce);
        _repositoryMock.Verify(r => r.SaveUrlAsync(It.Is<Url>(u =>
            u.Id != null && u.OriginalUrl == validUrl
        )), Times.Once);
    }

    [Fact]
    public async Task ShortenUrlAsync_WithInvalidUrl_ShouldThrowException()
    {
        await _useCase.Invoking(u => u.ShortenUrlAsync("abc"))
            .Should().ThrowAsync<InvalidOperationException>();
    }
}