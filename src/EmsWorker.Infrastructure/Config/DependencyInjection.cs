using EmsWorker.Application.Interfaces;
using EmsWorker.Infrastructure.Messaging;
using EmsWorker.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace EmsWorker.Infrastructure.Config;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.AddDynamoDb(configuration);
        services.AddKafka(configuration);
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        
        return services;
    }
}

