using Itau.UrlShortener.Application.Factories;

namespace Itau.UrlShortener.UnitTests.Application.Factories;

public class ShortenUrlResponseFactoryTests
{
    [Fact]
    public void CreateResponse_ShouldMapCorrectly()
    {
        var url = new Url("abcdefg", "https://www.google.com.br", DateTime.Now);

        var response = ShortenUrlResponseFactory.CreateResponse(url);

        response.Id.Should().Be(url.Id);
        response.OriginalUrl.Should().Be(url.OriginalUrl);
        response.CreatedAt.Should().Be(url.CreatedAt);
    }
}