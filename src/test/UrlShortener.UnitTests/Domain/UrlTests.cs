using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.UnitTests.DOmain;

public class UrlTests
{
    private const int urlSize = 7;

    [Fact]
    public void Shorten_WhenCalledWithEmptyOriginalUrl_ShouldThrowAnException()
    {
        var url = new Url();

        url.Invoking(u => u.Shorten())
            .Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Shorten_WhenCalledWithOriginalUrl_ShouldShortenTheUrl()
    {
        var url = new Url();
        url.OriginalUrl = "https://www.itau.com.br";

        url.Shorten();

        url._shortUrl.Should().NotBeNullOrEmpty();
        url._shortUrl.Should().HaveLength(urlSize);
    }
}