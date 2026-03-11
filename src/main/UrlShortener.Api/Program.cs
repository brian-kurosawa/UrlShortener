using Itau.UrlShortener.Api.Extensions;
using Itau.UrlShortener.Infra.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddServices();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
string connectionString = "Server=db;Database=url_db;Uid=root;Pwd=password123;";
var mysqlVersion = new MySqlServerVersion(new Version(8, 4, 8));
builder.Services.AddDbContext<UrlShortenerDbContext>(options =>
    options.UseMySql(connectionString, mysqlVersion));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseHttpsRedirection();
app.UseCors(c => c.AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()
);

app.Run();