using Acme.Core.Models;

namespace Acme.Core.Services
{
    public interface IVideoService
    {
        Task<IEnumerable<Video>> GetVideosAsync();

        Task<Video?> GetVideoByIdAsync(string id);

        Task<Video> CreateVideoAsync(CreateVideoRequest request);
    }
}
