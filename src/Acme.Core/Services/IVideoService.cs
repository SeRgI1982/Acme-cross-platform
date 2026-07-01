using Acme.Core.Models;

namespace Acme.Core.Services
{
    public interface IVideoService
    {
        Task<IEnumerable<Video>> GetVideosAsync();

        Task<Video?> GetVideoByIdAsync(string id);

        /// <summary>Create a new movie and persist it. Returns the created video with Id populated.</summary>
        Task<Video?> CreateMovieAsync(AddMovieParameters parameters);
    }
}
