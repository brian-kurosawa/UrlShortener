using Itau.UrlShortener.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace Itau.UrlShortener.Api.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        string connectionString = "Server=db;Database=url_db;Uid=root;Pwd=password123;";
        var mysqlVersion = new MySqlServerVersion(new Version(8, 4, 8));
        services.AddDbContext<UrlShortenerDbContext>(options =>
            options.UseMySql(connectionString, mysqlVersion));
        return services;
    }
}