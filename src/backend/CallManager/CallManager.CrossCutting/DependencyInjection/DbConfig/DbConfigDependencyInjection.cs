using CallManager.Infra.Data.EF;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CallManager.CrossCutting.DependencyInjection.DbConfig;

public static class DbConfigDependencyInjection
{
    public static IServiceCollection AddMySqlDependency(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CallManagerDbContext>(options =>
        {
            var connectionstrings = configuration["connectionstrings:mysql:defaultconnection"];
            options.UseMySql(connectionstrings, ServerVersion.AutoDetect(connectionstrings)).LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information).EnableSensitiveDataLogging();
        });

        return services;
    }

    public static IServiceCollection UpdateDatabase(this IServiceCollection services, IApplicationBuilder app)
    {
        var seconds = 60;
        var minutes = 20;
        var commandTimeout = seconds * minutes;

        using var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
        using var context = serviceScope.ServiceProvider.GetService<CallManagerDbContext>();
        context.Database.SetCommandTimeout(commandTimeout);

        if (context.Database.GetPendingMigrations().Any())
            context.Database.Migrate();
        context.Database.SetCommandTimeout(null);

        return services;
    }
}