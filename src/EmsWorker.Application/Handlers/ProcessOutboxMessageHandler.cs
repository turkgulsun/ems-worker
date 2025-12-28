using EmsWorker.Application.Interfaces;
using EmsWorker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmsWorker.Application.Handlers;

public class ProcessOutboxMessageHandler
{
    private readonly IOutboxRepository _outboxRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly ILogger<ProcessOutboxMessageHandler> _logger;

    public ProcessOutboxMessageHandler(
        IOutboxRepository outboxRepository,
        IMessageProducer messageProducer,
        ILogger<ProcessOutboxMessageHandler> logger)
    {
        _outboxRepository = outboxRepository;
        _messageProducer = messageProducer;
        _logger = logger;
    }

    public async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var pendingMessages = await _outboxRepository.GetPendingMessagesAsync(cancellationToken);

            foreach (var message in pendingMessages)
            {
                try
                {
                    // Publish message to Kafka
                    await _messageProducer.ProduceAsync(
                        topic: "energy-events",
                        eventType: message.EventType,
                        payload: message.Payload,
                        cancellationToken);

                    // Mark as processed
                    await _outboxRepository.MarkAsProcessedAsync(message.Id, cancellationToken);

                    _logger.LogInformation(
                        "Successfully processed outbox message {MessageId} with event type {EventType}",
                        message.Id,
                        message.EventType);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error processing outbox message {MessageId}. Message will be retried in next cycle",
                        message.Id);
                    // Continue processing other messages instead of failing the entire batch
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending messages from outbox");
            throw;
        }
    }
}

