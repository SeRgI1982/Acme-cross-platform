using Acme.Api.Data;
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
        public async Task<IActionResult> Create([FromBody] AddMovieRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var parameters = new AddMovieParameters
            {
                Title = request.Title,
                BulletText = request.BulletText ?? string.Empty,
                Description = request.Description ?? string.Empty,
                DurationMinutes = Math.Max(0, request.DurationMinutes),
                PosterUrl = request.PosterUrl ?? string.Empty
            };

            try
            {
                var created = await _videoService.CreateMovieAsync(parameters);
                if (created is null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Unable to create movie.");
                }

                return Ok(created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception)
            {
                // Log the exception where it originates before returning 500.
                // Logging is configured at DI level; this controller intentionally avoids
                // an ILogger dependency for simplicity.
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while creating the movie.");
            }
        }
    }
}
