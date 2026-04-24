using Microsoft.Extensions.DependencyInjection;

namespace CallManager.CrossCutting.DependencyInjection.AutoMapper.Config
{
    public static class MapperConfig
    {
        public static IServiceCollection AddMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(static assemblies => { assemblies.AddProfile(new MappingProfile()); });
            return services;
        }
    }
}