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

        public async Task<Video> AddVideoAsync(Video video)
        {
            if (string.IsNullOrWhiteSpace(video.Id))
            {
                video.Id = Guid.NewGuid().ToString();
            }

            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var entity = MapToEntity(video);
            dbContext.Videos.Add(entity);
            await dbContext.SaveChangesAsync();

            return video;
        }

        private static Video MapToModel(VideoEntity entity)
        {
            return new Video
            {
                Id = entity.Id,
                Title = entity.Title,
                BulletText = entity.BulletText,
                Description = entity.Description,
                Duration = entity.RunningTime,
                ArtUrl = entity.ArtUrl
            };
        }

        private static VideoEntity MapToEntity(Video video)
        {
            return new VideoEntity
            {
                Id = video.Id,
                Title = video.Title,
                BulletText = video.BulletText,
                Description = video.Description,
                RunningTime = video.Duration,
                ArtUrl = video.ArtUrl
            };
        }
    }
}
