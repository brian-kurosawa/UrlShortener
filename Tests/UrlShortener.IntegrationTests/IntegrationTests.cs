using System.Net;
using System.Net.Http.Json;

namespace UrlShortener.IntegrationTests;

public class IntegrationTests
{
    private HttpClient _httpClient = new();

    private const string baseUrl = "http://backend:8080/";
    private const string validUrl = "https://www.itau.com.br";

    public IntegrationTests()
    {
        _httpClient.BaseAddress = new(baseUrl);
    }

    [Fact]
    public async Task ValidUrl_ShouldReturn200WithUrlShortenedObject()
    {
        var requestContent = new
        {
            originalUrl = validUrl,
        };

        var response = await _httpClient.PostAsJsonAsync("v1/urls", requestContent);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var responseContent = await response.Content.ReadFromJsonAsync<ShortenUrlResponse>();
        Assert.Equal(validUrl, responseContent?.Data?.originalUrl);
    }
}
