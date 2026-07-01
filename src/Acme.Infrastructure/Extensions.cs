using Acme.Core.Repositories;
using Acme.Infrastructure.Repositories;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Acme.Infrastructure
{
    public static class Extensions
    {
        public static IServiceCollection AddAcmeInfrastructure(this IServiceCollection services, string? apiBaseAddress = null)
        {
            var baseAddress = string.IsNullOrWhiteSpace(apiBaseAddress)
                ? "http://localhost:5280/"
                : apiBaseAddress;

            services.AddAutoMapper(opt => opt.AddProfile<InfrastructureMappingProfile>())
                    .AddHttpClient<IVideoRepository, WebApiVideoRepository>(
                        client => client.BaseAddress = new Uri(baseAddress));

            return services;
        }
    }
}
