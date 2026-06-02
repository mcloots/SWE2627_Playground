using ITFPulse.Application.Publishing.Posts;
using ITFPulse.Infrastructure.Persistence.Publishing;
using ITFPulse.Infrastructure.Publishing.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ITFPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["CONNECTION_STRING"]
            ?? throw new InvalidOperationException("Environment variable 'ITFPULSE_CONNECTION_STRING' is not configured.");

        services.AddDbContext<PublishingDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IPostRepository, EfPostRepository>();

        return services;
    }
}
