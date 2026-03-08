using Itau.UrlShortener.Infra.Entities;
using Itau.UrlShortener.Infra.Repository;
using Itau.UrlShortener.UnitTests.Fixturs;

namespace Itau.UrlShortener.UnitTests.Infra;

public class UrlRepositoryTests : IClassFixture<DatabaseFixture>
{
    private DatabaseFixture _fixture;
    private readonly UrlRepository _repository;

    private const string urlMock = "https://www.itau.com.br";

    public UrlRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repository = new(_fixture.Context!);
    }

    [Fact]
    public async Task GetUrlByIdAsync_ShouldReturnCorrectly()
    {
        var entity = CreateEntityData("abcdefg");
        var resultado = await _repository.GetUrlByIdAsync(entity.Id);

        resultado.Should().NotBeNull();
        resultado.Id.Should().Be(entity.Id);
    }

    [Fact]
    public async Task GetUrlByIdAsync_WenNotAvailable_ShouldThrowAnException()
    {
        string id = "abcdefgh002";

        await _repository.Invoking(r => r.GetUrlByIdAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>();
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

    private static UrlDatabaseEntity CreateEntityData(string id)
        => new UrlDatabaseEntity
        {
            Id = id,
            OriginalUrl = urlMock,
            CreatedAt = DateTime.Now
        };
}