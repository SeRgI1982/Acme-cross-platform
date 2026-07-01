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

        public async Task<Video> AddVideoAsync(Video video)
        {
            Guard.IsNotNull(video);

            var dto = new CreateVideoDto
            {
                Id = video.Id,
                Title = video.Title,
                BulletText = video.BulletText,
                Description = video.Description,
                RunningTime = video.Duration,
                ArtUrl = video.ArtUrl
            };

            var response = await _client.PostAsJsonAsync("api/videos", dto);
            response.EnsureSuccessStatusCode();

            var resultDto = await response.Content.ReadFromJsonAsync<VideoDto>();
            var model = _mapper.Map<Video>(resultDto);
            return model;
        }
    }
}
