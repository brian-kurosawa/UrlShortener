using Itau.UrlShortener.Domain.Exceptions;

namespace Itau.UrlShortener.UnitTests.Domain;

public class UrlTests
{
    private const int ShortUrlIdSize = 7;
    private const string mainValidUrl = "https://www.itau.com.br";

    [Theory]
    [InlineData(mainValidUrl)]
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
    [InlineData("https://www.itau.com.br/contas/conta-corrente?conta=12345")]
    [InlineData("https://www.itau.com.br/contas/conta-corrente?conta=123&dac=0")]
    public void OriginalUrl_WhenSet_ShouldSetValueCorrectly(string validUrl)
    {
        var url = new Url("", validUrl);

        url.OriginalUrl.Should().Be(validUrl);
    }

    [Theory]
    [InlineData("www.itau.com.br")]
    [InlineData("itau.com.br")]
    [InlineData("aaahttps://www.itau.com.br/contas/conta-corrente")]
    [InlineData("")]
    public void OriginalUrl_WhenSettingInvalidValue_ShouldThrowAnException(string invalidUrl)
    {
        var acao = () => new Url("", invalidUrl);

        acao.Should().Throw<UrlValidationException>()
            .WithMessage("Formato de URL inválido");
    }

    [Fact]
    public void Url_WhenNotPassedAnId_ShouldGenerateValidId()
    {
        var url = new Url("", mainValidUrl);

        url.Id.Should().HaveLength(ShortUrlIdSize);
    }

    [Theory]
    [InlineData("abc1234")]
    [InlineData("1234567")]
    [InlineData("abcdefg")]
    [InlineData("ABCDEFG")]
    [InlineData("abcDEFG")]
    [InlineData("ABC1234")]
    [InlineData("123defg")]
    [InlineData("123DEFG")]
    public void Url_WhenPassedAValidId_ShouldSetTheValue(string id)
    {
        var url = new Url(id, mainValidUrl);

        url.Id.Should().Be(id);
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("12345678")]
    [InlineData("abcdáef")]
    [InlineData("zxjÃope")]
    public void Url_WhenPassedAnInvalidId_ShouldThrowException(string invalidId)
    {
        var acao = () => new Url(invalidId, mainValidUrl);

        acao.Should().Throw<UrlValidationException>()
            .WithMessage("Formato de ID inválido.");
    }

    [Fact]
    public void Url_SettingCreatedAt_ShouldReflectNewValue()
    {
        var date = DateTime.Now.AddDays(-90);

        var url = new Url("abcdefg", mainValidUrl, date);

        url.CreatedAt.Should().Be(date);
    }

    [Fact]
    public void Expired_WhenNotExpired_ShouldReturnTrue()
    {
        var url = new Url("abcdefg", mainValidUrl);
        url.ExpiresAt = DateTime.Now.AddDays(90);

        var result = url.Expired();

        result.Should().BeTrue();
    }


    [Fact]
    public void Expired_WhenExpiresAtNull_ShouldReturnTrueShouldReturnTrue()
    {
        var url = new Url("abcdefg", mainValidUrl);
        url.ExpiresAt = null;

        var result = url.Expired();

        result.Should().BeTrue();
    }

    [Fact]
    public void Expired_WhenExpired_ShouldReturnFalse()
    {
        var url = new Url("abcdefg", mainValidUrl);
        url.ExpiresAt = DateTime.Now.AddDays(-30);

        var result = url.Expired();

        result.Should().BeFalse();
    }

    [Fact]
    public void Url_ShouldExpiresIn90Days()
    {
        var url = new Url(null, mainValidUrl);
        var dateExpired = DateOnly.FromDateTime(url.ExpiresAt ?? DateTime.Today);
        var dateToday = DateOnly.FromDateTime(DateTime.Today);

        dateToday.Should().NotBe(dateExpired);
        dateToday.AddDays(90).Should().Be(dateExpired);
    }
}