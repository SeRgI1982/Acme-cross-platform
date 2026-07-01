using Acme.Core.Repositories;
using Acme.Infrastructure.Repositories;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Acme.Infrastructure
{
    public static class Extensions
    {
        public static IServiceCollection AddAcmeInfrastructure(this IServiceCollection services)
        {
            services.AddAutoMapper(opt => opt.AddProfile<InfrastructureMappingProfile>())
                    //.AddSingleton<IVideoRepository, InMemoryVideoRepository>()
                    .AddSingleton<IVideoRepository, FileVideoRepository>();
                    //.AddHttpClient<IVideoRepository, WebApiVideoRepository>(
                    //client => client.BaseAddress = new Uri(@"https://your.apiwebsite.com/"));
            return services;
        }
    }
}
