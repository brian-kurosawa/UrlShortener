using Itau.UrlShortener.Api.Extensions;
using Itau.UrlShortener.Infra.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddServices();
string connectionString = "Server=localhost;Database=url_db;Uid=root;Pwd=password123;";
builder.Services.AddDbContext<UrlShortenerDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.UseHttpsRedirection();

app.Run();