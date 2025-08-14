using Microsoft.Extensions.DependencyInjection;
using RealTimePoll.Application.Interfaces;
using RealTimePoll.Application.Services;
using RealTimePoll.Infrastructure.Persistence;

namespace RealTimePoll.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPollRepository, InMemoryPollRepository>();
        services.AddScoped<PollService>();

        return services;
    }
}
