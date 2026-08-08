using Elyndor.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Elyndor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddElyndorInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GameDatabase")
            ?? throw new InvalidOperationException("ConnectionStrings:GameDatabase is required.");
        services.AddDbContext<GameDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IDevelopmentAdminService, DevelopmentAdminService>();
        services.AddSingleton<IRandomSource, RandomSource>();
        return services;
    }
}
