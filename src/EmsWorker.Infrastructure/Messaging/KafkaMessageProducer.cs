using Confluent.Kafka;
using EmsWorker.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmsWorker.Infrastructure.Messaging;

public class KafkaMessageProducer : IMessageProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaMessageProducer> _logger;

    public KafkaMessageProducer(ProducerConfig config, ILogger<KafkaMessageProducer> logger)
    {
        _logger = logger;
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task ProduceAsync(string topic, string eventType, string payload, CancellationToken cancellationToken = default)
    {
        try
        {
            var message = new Message<string, string>
            {
                Key = eventType,
                Value = payload
            };

            var deliveryResult = await _producer.ProduceAsync(topic, message, cancellationToken);

            _logger.LogInformation(
                "Message delivered to topic {Topic}, partition {Partition}, offset {Offset}",
                deliveryResult.Topic,
                deliveryResult.Partition,
                deliveryResult.Offset);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(
                ex,
                "Failed to deliver message to topic {Topic}: {Error}",
                topic,
                ex.Error.Reason);
            throw;
        }
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}

