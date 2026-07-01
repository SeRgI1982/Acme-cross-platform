using Acme.Core.Models;

namespace Acme.Core.Repositories
{
    public interface IVideoRepository
    {
        public Task<IEnumerable<Video>> GetVideosAsync();

        public Task<Video?> GetVideoByIdAsync(string id);

        public Task<Video> CreateVideoAsync(CreateVideoRequest request);
    }
}
