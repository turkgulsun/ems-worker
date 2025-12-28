namespace EmsWorker.Application.Interfaces;

public interface IMessageProducer
{
    Task ProduceAsync(string topic, string eventType, string payload, CancellationToken cancellationToken = default);
}

