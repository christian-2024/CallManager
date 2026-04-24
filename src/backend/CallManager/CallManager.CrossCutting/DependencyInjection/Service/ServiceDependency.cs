using CallManager.Domain.Interfaces.Services;
using CallManager.Service.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CallManager.CrossCutting.DependencyInjection.Service;

public static class ServiceDependency
{
    public static IServiceCollection AddServiceDependency(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<IStateService, StateService>();
        services.AddScoped<ICompanyService, CompanyService>();

        return services;
    }
}