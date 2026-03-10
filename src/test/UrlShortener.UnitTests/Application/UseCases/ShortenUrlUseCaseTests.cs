using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;

namespace Itau.UrlShortener.UnitTests.Application.UseCases;

[Collection(nameof(DatabaseFixture))]
public class ShortenUrlUseCaseTests
{
    private readonly UrlRepository _repository;
    private readonly ShortenUrlUseCase _useCase;
    private DatabaseFixture _fixture;

    private const string validUrl = "https://www.itau.com.br";

    public ShortenUrlUseCaseTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repository = new(_fixture.Context);
        _useCase = new(_repository);
    }

    [Fact]
    public async Task ShortenUrlAsync_ShouldRunCorrectly()
    {
        int currentAmount = _fixture.Context.Set<UrlDatabaseEntity>()
            .Count();

        var result = await _useCase.ShortenUrlAsync(validUrl);

        _fixture.Context.Set<UrlDatabaseEntity>()
            .Count().Should().Be(currentAmount + 1);
        result.OriginalUrl.Should().Be(validUrl);
    }

    [Fact]
    public async Task ShortenUrlAsync_WithInvalidUrl_ShouldThrowException()
    {
        await _useCase.Invoking(u => u.ShortenUrlAsync("abc"))
            .Should().ThrowAsync<UrlValidationException>();
    }
}