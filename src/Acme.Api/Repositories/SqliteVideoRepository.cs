using Acme.Api.Data;
using Acme.Core.Models;
using Acme.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Acme.Api.Repositories
{
    internal class SqliteVideoRepository : IVideoRepository
    {
        private readonly IDbContextFactory<VideoDbContext> _dbContextFactory;

        public SqliteVideoRepository(IDbContextFactory<VideoDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<IEnumerable<Video>> GetVideosAsync()
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var entities = await dbContext.Videos
                .AsNoTracking()
                .OrderBy(video => video.Title)
                .ToListAsync();

            return entities.Select(MapToModel);
        }

        public async Task<Video?> GetVideoByIdAsync(string id)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var entity = await dbContext.Videos
                .AsNoTracking()
                .FirstOrDefaultAsync(video => video.Id == id);

            return entity is null ? null : MapToModel(entity);
        }

        public async Task<Video?> AddVideoAsync(Video video)
        {
            if (video is null)
            {
                return null;
            }

            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var entity = new VideoEntity
            {
                Id          = string.IsNullOrWhiteSpace(video.Id)      ? Guid.NewGuid().ToString() : video.Id,
                Title       = video.Title        ?? string.Empty,
                BulletText  = video.BulletText   ?? string.Empty,
                Description = video.Description  ?? string.Empty,
                RunningTime = Math.Max(0, video.Duration),
                ArtUrl      = video.ArtUrl       ?? string.Empty
            };

            dbContext.Videos.Add(entity);
            await dbContext.SaveChangesAsync();

            return MapToModel(entity);
        }

        private static Video MapToModel(VideoEntity entity)
        {
            return new Video
            {
                Id          = entity.Id,
                Title       = entity.Title,
                BulletText  = entity.BulletText,
                Description = entity.Description,
                Duration    = entity.RunningTime,
                ArtUrl      = entity.ArtUrl
            };
        }
    }
}
