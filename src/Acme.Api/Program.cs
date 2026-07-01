using Acme.Api.Data;
using Acme.Api.Repositories;
using Acme.Core;
using Acme.Core.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("Videos")
    ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "Data", "videos.db")}";

var dataDirectory = Path.GetDirectoryName(connectionString.Replace("Data Source=", string.Empty, StringComparison.OrdinalIgnoreCase));
if (!string.IsNullOrWhiteSpace(dataDirectory))
{
    Directory.CreateDirectory(dataDirectory);
}

builder.Services.AddDbContextFactory<VideoDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddSingleton<IVideoRepository, SqliteVideoRepository>();
builder.Services.AddAcmeCore(includeUiServices: false);

var app = builder.Build();

await VideoDbInitializer.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
