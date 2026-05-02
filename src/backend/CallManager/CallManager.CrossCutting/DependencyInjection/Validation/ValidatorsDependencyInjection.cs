using FluentValidation;
using CallManager.Domain.Entities;
using CallManager.Service.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public static class ValidatorsDependencyInjection
{
    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<User>, UserValidation>();
        services.AddScoped<IValidator<City>, CityValidation>();
        services.AddScoped<IValidator<Company>, CompanyValidation>();
        services.AddScoped<IValidator<Ticket>, TicketValidation>();
        return services;
    }
}