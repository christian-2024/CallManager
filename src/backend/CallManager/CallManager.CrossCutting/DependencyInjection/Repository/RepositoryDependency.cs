using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CallManager.CrossCutting.DependencyInjection.Repository;

public static class RepositoryDependency
{
    public static IServiceCollection AddMySqlRepositoryDependency(this IServiceCollection services)
    {
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}