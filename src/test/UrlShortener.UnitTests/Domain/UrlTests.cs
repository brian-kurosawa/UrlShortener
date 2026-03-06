using Itau.UrlShortener.Domain.Entities;

namespace Itau.UrlShortener.UnitTests.DOmain;

public class UrlTests
{
    private const int urlSize = 7;

    [Fact]
    public void Shorten_WhenCalledWithOriginalUrl_ShouldShortenTheUrl()
    {
        var url = new Url("https://www.itau.com.br");

        url.Shorten();

        url._shortUrl.Should().NotBeNullOrEmpty();
        url._shortUrl.Should().HaveLength(urlSize);
    }

    [Theory]
    [InlineData("www.itau.com.br")]
    [InlineData("itau.com.br")]
    [InlineData("")]
    public void OriginalUrl_WhenSettingInvalidValue_ShouldThrowAnException(string invalidUrl)
    {
        var acao = () => new Url(invalidUrl);

        acao.Should().Throw<InvalidOperationException>();
    }
}