using Confluent.Kafka;
using EmsWorker.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace EmsWorker.Infrastructure.Messaging;

public static class KafkaConfiguration
{
    public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration)
    {
        var kafkaConfig = configuration.GetSection("Kafka");
        var bootstrapServers = kafkaConfig["BootstrapServers"] ?? "localhost:9092";

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            ClientId = "ems-worker-producer",
            Acks = Acks.All,
            EnableIdempotence = true
        };

        services.AddSingleton(producerConfig);
        services.AddSingleton<IMessageProducer, KafkaMessageProducer>();

        return services;
    }
}

