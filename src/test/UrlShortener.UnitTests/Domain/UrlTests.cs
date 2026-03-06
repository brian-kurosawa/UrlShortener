namespace Itau.UrlShortener.UnitTests.DOmain;

public class UrlTests
{
    private const int urlSize = 7;

    [Theory]
    [InlineData("https://www.itau.com.br")]
    [InlineData("http://www.itau.com.br")]
    [InlineData("https://itau.com.br")]
    [InlineData("http://itau.com.br")]
    [InlineData("http://itau.com")]
    [InlineData("https://itau.com")]
    [InlineData("https://www.itau.com")]
    [InlineData("http://www.itau.com")]
    [InlineData("https://www.itau.com.br/contas/conta-corrente")]
    [InlineData("http://www.itau.com.br/contas/conta-corrente")]
    [InlineData("https://www.itau.com.br/contas")]
    [InlineData("http://www.itau.com.br/contas")]
    public void OriginalUrl_WhenSet_ShouldSetValueCorrectly(string validUrl)
    {
        var url = new Url(validUrl);

        url.OriginalUrl.Should().Be(validUrl);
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

    [Fact]
    public void Shorten_WhenCalledWithValidUrl_ShouldShortenTheUrl()
    {
        var url = new Url("https://www.itau.com.br");

        url.Shorten();

        url._shortUrl.Should().NotBeNullOrEmpty();
        url._shortUrl.Should().HaveLength(urlSize);
    }
}