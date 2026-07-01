using Acme.Core.Models;
using Acme.Core.Repositories;
using CommunityToolkit.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Acme.Core.Services
{
    internal class VideoService : IVideoService
    {
        private readonly IVideoRepository _repository;
        private readonly ILogger _logger;

        public VideoService(IVideoRepository repository, ILoggerProvider loggerProvider)
        {
            Guard.IsNotNull(nameof(loggerProvider));
            Guard.IsNotNull(nameof(repository));

            _logger = loggerProvider.CreateLogger(nameof(VideoService));
            _repository = repository;
        }

        public async Task<IEnumerable<Video>> GetVideosAsync()
        {
            try
            {
                var videos = await _repository.GetVideosAsync();
                return videos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to gather videos.");
                throw;
            }
        }

        public async Task<Video?> GetVideoByIdAsync(string id)
        {
            Guard.IsNotNullOrWhiteSpace(id);

            try
            {
                var video = await _repository.GetVideoByIdAsync(id);
                return video;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to gather video by id '{id}'.", id);
                throw;
            }
        }

        public async Task<Video?> CreateMovieAsync(AddMovieParameters parameters)
        {
            Guard.IsNotNull(parameters, nameof(parameters));

            if (string.IsNullOrWhiteSpace(parameters.Title))
            {
                _logger.LogWarning("Create movie rejected: Title is empty.");
                throw new ArgumentException("Title must not be empty.", nameof(parameters.Title));
            }

            try
            {
                var video = new Video
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = parameters.Title.Trim(),
                    BulletText = parameters.BulletText ?? string.Empty,
                    Description = parameters.Description ?? string.Empty,
                    Duration = Math.Max(0, parameters.DurationMinutes) * 60,
                    ArtUrl = parameters.PosterUrl ?? string.Empty
                };

                var result = await _repository.AddVideoAsync(video);
                _logger.LogInformation("Movie created: '{title}'.", video.Title);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to create movie '{title}'.", parameters.Title);
                throw;
            }
        }
    }
}
