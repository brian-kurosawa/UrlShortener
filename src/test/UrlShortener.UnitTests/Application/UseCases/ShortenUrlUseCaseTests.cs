using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace Itau.UrlShortener.UnitTests.Application.UseCases;

[Collection(nameof(DatabaseFixture))]
public class ShortenUrlUseCaseTests
{
    private readonly UrlRepository _repository;
    private readonly ShortenUrlUseCase _useCase;
    private readonly Mock<ILogger<ShortenUrlUseCase>> _shortenUrlLoggerMock = new();
    private readonly Mock<ILogger<UrlRepository>> _loggerMock = new();
    private DatabaseFixture _fixture;

    private const string validUrl = "https://www.itau.com.br";

    public ShortenUrlUseCaseTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repository = new(_fixture.Context!, _loggerMock.Object);
        _useCase = new(_repository, _shortenUrlLoggerMock.Object);
    }

    [Fact]
    public async Task ShortenUrlAsync_ShouldRunCorrectly()
    {
        int currentAmount = _fixture.Context.Set<UrlDatabaseEntity>()
            .Count();

        var result = await _useCase.ShortenUrlAsync(validUrl);

        _fixture.Context.Set<UrlDatabaseEntity>()
            .Count().Should().Be(currentAmount + 1);
        result.Data.OriginalUrl.Should().Be(validUrl);
    }

    [Fact]
    public async Task ShortenUrlAsync_WithInvalidUrl_ShouldThrowException()
    {
        await _useCase.Invoking(u => u.ShortenUrlAsync("abc"))
            .Should().ThrowAsync<UrlValidationException>();
    }
}