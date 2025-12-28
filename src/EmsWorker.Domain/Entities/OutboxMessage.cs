using Amazon.DynamoDBv2.DataModel;

namespace EmsWorker.Domain.Entities;

[DynamoDBTable("OutboxMessages")]
public class OutboxMessage
{
    [DynamoDBHashKey]
    public string Id { get; set; } = string.Empty;
    
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public bool IsProcessed { get; set; }

    // Parameterless constructor required by DynamoDB
    public OutboxMessage()
    {
    }
}
