using Acme.Core.Models;
using Acme.Core.Repositories;
using CommunityToolkit.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Acme.Core.Services
{
    internal class VideoService : IVideoService
    {
        // Service doesn't need to know what kind of provider deliver data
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
                // Of course, it is simple example but we can provide more features into service (caching, notifications etc.)
                // If we wish to have application service, it can contains even business logic like in domain services - whole business process
                // Of course, in thin client, the logic is on the backend side and such service only delegates commands/requests.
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

        public async Task<Video> CreateVideoAsync(CreateVideoRequest request)
        {
            Guard.IsNotNull(request);

            try
            {
                var video = await _repository.CreateVideoAsync(request);
                return video;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to create video with title '{title}'.", request.Title);
                throw;
            }
        }
    }
}
