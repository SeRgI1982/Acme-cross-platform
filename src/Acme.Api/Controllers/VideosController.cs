using Acme.Api.Models;
using Acme.Core.Models;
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

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateVideoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new { error = "Title is required." });
            }

            var video = new Video
            {
                Id = Guid.NewGuid().ToString(),
                Title = dto.Title.Trim(),
                BulletText = dto.BulletText ?? string.Empty,
                Description = dto.Description ?? string.Empty,
                Duration = dto.RunningTime,
                ArtUrl = dto.ArtUrl ?? string.Empty
            };

            var createdVideo = await _videoService.AddVideoAsync(video);
            return CreatedAtAction(nameof(GetById), new { id = createdVideo.Id }, createdVideo);
        }
    }
}
