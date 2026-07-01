using Acme.Api.Contracts;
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
        public async Task<IActionResult> Create([FromBody] CreateVideoRequestDto request)
        {
            if (request is null)
            {
                return BadRequest(new ProblemDetails { Title = "Validation failed", Detail = "Request body is required." });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ProblemDetails { Title = "Validation failed", Detail = "Title is required." });
            }

            try
            {
                var createRequest = new CreateVideoRequest
                {
                    Title = request.Title.Trim(),
                    BulletText = request.BulletText,
                    Description = request.Description,
                    DurationMinutes = request.DurationMinutes,
                    PosterUrl = request.PosterUrl
                };

                var createdVideo = await _videoService.CreateVideoAsync(createRequest);
                return Ok(createdVideo);
            }
            catch (Exception ex)
            {
                return Problem(title: "Unable to create video.", detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
