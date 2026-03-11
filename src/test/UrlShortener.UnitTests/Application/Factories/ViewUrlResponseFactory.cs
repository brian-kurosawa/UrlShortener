using Itau.UrlShortener.Application.Factories;

namespace Itau.UrlShortener.UnitTests.Application.Factories;

public class ViewUrlResponseFactoryTests
{
    [Fact]
    public void CreateResponse_ShouldMapCorrectly()
    {
        var url = new Url("abcdefg", "https://www.google.com.br", DateTime.Now);

        var response = ViewUrlResponseFactory.CreateResponse(url);

        response.Id.Should().Be(url.Id);
        response.OriginalUrl.Should().Be(url.OriginalUrl);
        response.CreatedAt.Should().Be(url.CreatedAt);
        response.clickCount.Should().Be(url.Clicks);
    }
}