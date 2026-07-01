using Acme.Core.Models;
using Acme.Core.Repositories;
using Acme.Infrastructure.Dtos;
using AutoMapper;
using CommunityToolkit.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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

        public async Task<Video> CreateVideoAsync(CreateVideoRequest request)
        {
            Guard.IsNotNull(request);

            var dto = _mapper.Map<CreateVideoDto>(request);
            using var response = await _client.PostAsJsonAsync("api/videos", dto);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await TryExtractErrorMessageAsync(response);
                throw new InvalidOperationException(errorMessage);
            }

            var createdDto = await response.Content.ReadFromJsonAsync<VideoDto>();
            if (createdDto is null)
            {
                throw new InvalidOperationException("The server returned an empty response.");
            }

            return _mapper.Map<Video>(createdDto);
        }

        private static async Task<string> TryExtractErrorMessageAsync(HttpResponseMessage response)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                return $"Request failed with status code {(int)response.StatusCode}.";
            }

            try
            {
                var problem = JsonSerializer.Deserialize<ProblemDetailsDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (!string.IsNullOrWhiteSpace(problem?.Detail))
                {
                    return problem.Detail;
                }

                if (!string.IsNullOrWhiteSpace(problem?.Title))
                {
                    return problem.Title;
                }
            }
            catch
            {
            }

            return responseContent;
        }

        private class ProblemDetailsDto
        {
            public string? Title { get; set; }

            public string? Detail { get; set; }
        }
    }
}
