namespace EmsWorker.Domain.Events;

public class OutboxMessageProcessedEvent
{
    public string MessageId { get; }
    public string EventType { get; }
    public string Payload { get; }
    public DateTime ProcessedAt { get; }

    public OutboxMessageProcessedEvent(string messageId, string eventType, string payload, DateTime processedAt)
    {
        MessageId = messageId;
        EventType = eventType;
        Payload = payload;
        ProcessedAt = processedAt;
    }
}

