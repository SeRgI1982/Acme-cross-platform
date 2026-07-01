using Acme.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Acme.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly IVideoService _videoService;

        public VideosController(IVideoService videoService)
        {
            _videoService = videoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var videos = await _videoService.GetVideosAsync();
            return Ok(videos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var video = await _videoService.GetVideoByIdAsync(id);
            if (video is null)
            {
                return NotFound();
            }

            return Ok(video);
        }
    }
}
