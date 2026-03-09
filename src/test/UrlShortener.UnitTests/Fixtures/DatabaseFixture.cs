using Itau.UrlShortener.Infra.Context;
using Itau.UrlShortener.Infra.Entities;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MySql;

namespace Itau.UrlShortener.UnitTests.Fixtures;

public class DatabaseFixture : IAsyncLifetime
{
    private const string defaultPassword = "password123";
    private const string defaultDatabase = "url_db";
    private const string validUrlMock = "https://www.itau.com.br";

    private readonly MySqlContainer _container = new MySqlBuilder("mysql:8.4.8")
        .WithPortBinding(3306)
        .WithPassword(defaultPassword)
        .WithDatabase(defaultDatabase)
        .Build();

    public UrlShortenerDbContext? Context { get; private set; }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        BuildContext();
        CreateDefaultMockData();
    }

    private void BuildContext()
    {
        var serverVersion = new MySqlServerVersion(new Version(8, 4, 8));
        var contextOptions = new DbContextOptionsBuilder<UrlShortenerDbContext>()
            .UseMySql($"Server=localhost;Database={defaultDatabase};Uid=root;Pwd={defaultPassword};", serverVersion)
            .Options;

        Context = new(contextOptions);
        Context.Database.EnsureCreated();
    }

    private void CreateDefaultMockData()
    {
        var url1 = new UrlDatabaseEntity
        {
            Id = "abcdefg",
            OriginalUrl = validUrlMock,
            CreatedAt = DateTime.Now,
            Clicks = 0,
            ExpiresAt = DateTime.Now.AddDays(90)
        };

        var url2 = new UrlDatabaseEntity
        {
            Id = "1234567",
            OriginalUrl = validUrlMock,
            CreatedAt = DateTime.Now,
            Clicks = 0,
            ExpiresAt = DateTime.Now.AddDays(90)
        };

        var expiredUrl = new UrlDatabaseEntity
        {
            Id = "expired",
            OriginalUrl = validUrlMock,
            CreatedAt = DateTime.Now.AddMonths(-2),
            ExpiresAt = DateTime.Now.AddDays(-5),
            Clicks = 20
        };

        Context!.Set<UrlDatabaseEntity>().Add(url1);
        Context!.Set<UrlDatabaseEntity>().Add(url2);
        Context!.Set<UrlDatabaseEntity>().Add(expiredUrl);
        Context!.SaveChanges();
    }

    public async Task DisposeAsync()
    {
        await _container.StopAsync();
    }
}