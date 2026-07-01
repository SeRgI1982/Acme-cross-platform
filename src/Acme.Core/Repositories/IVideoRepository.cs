using Acme.Core.Models;

namespace Acme.Core.Repositories
{
    public interface IVideoRepository
    {
        Task<IEnumerable<Video>> GetVideosAsync();

        Task<Video?> GetVideoByIdAsync(string id);

        /// <summary>Persists a new video to the underlying store and returns it (with Id populated).</summary>
        Task<Video?> AddVideoAsync(Video video);
    }
}
