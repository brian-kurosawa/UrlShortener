using Itau.UrlShortener.Application.UseCases;
using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;

namespace Itau.UrlShortener.UnitTests.UseCases;

[Collection(nameof(DatabaseFixture))]
public class RedirectUrlUseCaseTests
{
    private readonly UrlRepository _repository;
    private readonly RedirectUrlUseCase _useCase;

    private DatabaseFixture _databaseFixture;

    public RedirectUrlUseCaseTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        _repository = new(_databaseFixture.Context!);
        _useCase = new(_repository);
    }

    [Fact]
    public async Task RedirectAsync_WhenPassedValidId_ShouldReturnCorrectly()
    {
        string id = "1234567";
        var entity = _databaseFixture.Context.Set<UrlDatabaseEntity>()
            .SingleOrDefault(e => e.Id == id);
        int actualClicks = entity.Clicks;

        var result = await _useCase.RedirectAsync(id);

        result.Id.Should().Be(id);
        result.OriginalUrl.Should().Be(entity?.OriginalUrl);
        result.Clicks.Should().Be(actualClicks + 1);
    }

    [Fact]
    public async Task RedirectAsync_WhenQueryingAnInvalidId_ShouldThrowAnException()
    {
        await _useCase.Invoking(u => u.RedirectAsync("abcdefg001"))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task RedirectAsync_WhenQueryingExpiredUrl_ShouldThrowAnException()
    {
        await _useCase.Invoking(u => u.RedirectAsync("expired"))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("URL expirada");
    }
}