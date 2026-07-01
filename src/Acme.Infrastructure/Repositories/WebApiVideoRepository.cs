using Acme.Core.Models;
using Acme.Core.Repositories;
using Acme.Infrastructure.Dtos;
using AutoMapper;
using CommunityToolkit.Diagnostics;
using System.Net;
using System.Net.Http.Json;

namespace Acme.Infrastructure.Repositories
{
    internal class WebApiVideoRepository : IVideoRepository
    {
        private readonly IMapper _mapper;
        private readonly HttpClient _client;

        public WebApiVideoRepository(HttpClient client, IMapper mapper)
        {
            Guard.IsNotNull(nameof(client));
            Guard.IsNotNull(nameof(mapper));

            _client = client;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Video>> GetVideosAsync()
        {
            const string requestUri = "api/videos";
            var result = await _client.GetFromJsonAsync<List<VideoDto>>(requestUri);
            var dtos = result ?? new List<VideoDto>();
            var models = _mapper.Map<IEnumerable<Video>>(dtos);
            return models;
        }

        public async Task<Video?> GetVideoByIdAsync(string id)
        {
            Guard.IsNotNullOrWhiteSpace(id);

            VideoDto? dto;
            try
            {
                dto = await _client.GetFromJsonAsync<VideoDto>($"api/videos/{id}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (dto is null)
            {
                return null;
            }

            var model = _mapper.Map<Video>(dto);
            return model;
        }

        public async Task<Video?> AddVideoAsync(Video video)
        {
            Guard.IsNotNull(video, nameof(video));

            if (string.IsNullOrWhiteSpace(video.Title))
            {
                throw new ArgumentException("Title must not be empty.", nameof(video.Title));
            }

            try
            {
                var requestDto = new AddMovieRequestDto
                {
                    Title = video.Title,
                    BulletText = video.BulletText ?? string.Empty,
                    Description = video.Description ?? string.Empty,
                    DurationMinutes = Math.Max(0, video.Duration / 60),
                    PosterUrl = video.ArtUrl ?? string.Empty
                };

                var httpResult = await _client.PostAsJsonAsync("api/videos", requestDto);

                if (httpResult.IsSuccessStatusCode)
                {
                    var createdDto = await httpResult.Content.ReadFromJsonAsync<VideoDto>();
                    return createdDto is null ? null : _mapper.Map<Video>(createdDto);
                }

                // Non-success responses - surface the error from the backend.
                var body = await httpResult.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Failed to create movie: {(int)httpResult.StatusCode} {httpResult.ReasonPhrase}",
                    null,
                    httpResult.StatusCode);
            }
            catch (HttpRequestException ex) when (!string.Equals(ex.Message?.Substring(0, 32), "Failed to create movie:", StringComparison.Ordinal))
            {
                // Re-throw the non-server error unchanged.
                throw;
            }
        }
    }
}
