using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Domain.Exceptions;
using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace Itau.UrlShortener.UnitTests.Application.UseCases;

[Collection(nameof(DatabaseFixture))]
public class RedirectUrlUseCaseTests
{
    private readonly UrlRepository _repository;
    private readonly RedirectUrlUseCase _useCase;
    private readonly Mock<ILogger<UrlRepository>> _loggerMock = new();

    private DatabaseFixture _databaseFixture;

    public RedirectUrlUseCaseTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        _repository = new(_databaseFixture.Context!, _loggerMock.Object);
        _useCase = new(_repository);
    }

    [Fact]
    public async Task RedirectAsync_WhenPassedValidId_ShouldReturnCorrectly()
    {
        string id = "1234567";
        var entity = _databaseFixture!.Context!.Set<UrlDatabaseEntity>()
            .SingleOrDefault(e => e.Id == id);
        int actualClicks = entity!.Clicks;

        var result = await _useCase.RedirectAsync(id);

        result.Should().Be(entity?.OriginalUrl);
        entity!.Clicks.Should().Be(actualClicks + 1);
    }

    [Fact]
    public async Task RedirectAsync_WhenQueryingAnInvalidId_ShouldThrowAnException()
    {
        await _useCase.Invoking(u => u.RedirectAsync("abcdefg001"))
            .Should().ThrowAsync<UrlValidationException>();
    }

    [Fact]
    public async Task RedirectAsync_WhenQueryingExpiredUrl_ShouldThrowAnException()
    {
        await _useCase.Invoking(u => u.RedirectAsync("expired"))
            .Should().ThrowAsync<UrlValidationException>()
            .WithMessage("URL expirada");
    }
}