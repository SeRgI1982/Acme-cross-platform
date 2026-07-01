using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Acme.Api.Data
{
    internal static class VideoDbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
        {
            await using var scope = services.CreateAsyncScope();
            var serviceProvider = scope.ServiceProvider;

            var context = serviceProvider.GetRequiredService<VideoDbContext>();
            var environment = serviceProvider.GetRequiredService<IWebHostEnvironment>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("VideoDbInitializer");

            await context.Database.EnsureCreatedAsync(cancellationToken);

            if (await context.Videos.AnyAsync(cancellationToken))
            {
                return;
            }

            var seedPath = ResolveSeedPath(environment.ContentRootPath);
            if (!File.Exists(seedPath))
            {
                logger.LogWarning("Seed file was not found at path: {SeedPath}", seedPath);
                return;
            }

            await using var stream = File.OpenRead(seedPath);
            var dtos = await JsonSerializer.DeserializeAsync<List<SeedVideoDto>>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }, cancellationToken);

            if (dtos is null || dtos.Count == 0)
            {
                return;
            }

            var entities = dtos.Select(dto => new VideoEntity
            {
                Id = dto.Id,
                Title = dto.Title,
                BulletText = dto.BulletText,
                Description = dto.Description,
                RunningTime = dto.RunningTime,
                ArtUrl = dto.ArtUrl
            });

            await context.Videos.AddRangeAsync(entities, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Seeded {Count} videos into SQLite database.", dtos.Count);
        }

        private static string ResolveSeedPath(string contentRootPath)
        {
            var paths = new[]
            {
                Path.Combine(contentRootPath, "SeedData", "uwpvideos.json"),
                Path.Combine(AppContext.BaseDirectory, "SeedData", "uwpvideos.json"),
                Path.Combine(contentRootPath, "..", "Acme.Infrastructure", "Resources", "uwpvideos.json")
            };

            return paths.FirstOrDefault(File.Exists) ?? paths[0];
        }
    }
}
