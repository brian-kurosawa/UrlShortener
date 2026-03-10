using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace Itau.UrlShortener.UnitTests.Infra;

[Collection(nameof(DatabaseFixture))]
public class UrlRepositoryTests
{
    private DatabaseFixture _fixture;
    private Mock<ILogger<UrlRepository>> _loggerMock = new();
    private readonly UrlRepository _repository;

    private const string urlMock = "https://www.itau.com.br";

    public UrlRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repository = new(_fixture.Context!, _loggerMock.Object);
    }

    [Fact]
    public async Task GetUrlByIdAsync_ShouldReturnCorrectly()
    {
        string id = "abcdefg";
        var resultado = await _repository.GetUrlByIdAsync(id);

        resultado.Should().NotBeNull();
        resultado.Id.Should().Be(id);
    }

    [Fact]
    public async Task GetUrlByIdAsync_WenNotAvailable_ShouldReturnNull()
    {
        string id = "abcdefgh002";

        var result = await _repository.GetUrlByIdAsync(id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task SaveUrlAsync_ShouldAddIntoTheRepository()
    {
        var url = new Url(null, urlMock, null);
        string id = url.Id;

        await _repository.SaveUrlAsync(url);

        _fixture.Context!.Set<UrlDatabaseEntity>()
            .Where(u => u.Id == id)
            .Count()
            .Should().NotBe(0);
    }

    [Fact]
    public async Task UpdateUrlAsync_WhenPassedInvalidId_ShouldThrowAnException()
    {
        var inexistentUrl = new Url("404nf42", urlMock, DateTime.Now);

        await _repository.Invoking(r => r.UpdateUrlAsync(inexistentUrl))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task UpdateUrlAsync_ShouldUpdateUrl()
    {
        string id = "abcdefg";
        var url = await _repository.GetUrlByIdAsync(id);
        int actualClicks = url.Clicks;
        url.Clicks++;

        await _repository.UpdateUrlAsync(url);

        var updatedUrl = _fixture.Context.Set<UrlDatabaseEntity>()
            .SingleOrDefault(u => u.Id == id);
        updatedUrl.Clicks.Should().Be(actualClicks + 1);
    }
}