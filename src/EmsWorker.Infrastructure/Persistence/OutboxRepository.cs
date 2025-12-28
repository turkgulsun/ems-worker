using Amazon.DynamoDBv2.DataModel;
using EmsWorker.Application.Interfaces;
using EmsWorker.Domain.Entities;

namespace EmsWorker.Infrastructure.Persistence;

public class OutboxRepository : IOutboxRepository
{
    private readonly IDynamoDBContext _dynamoDbContext;

    public OutboxRepository(IDynamoDBContext dynamoDbContext)
    {
        _dynamoDbContext = dynamoDbContext;
    }

    public async Task<IEnumerable<OutboxMessage>> GetPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        var allMessages = await _dynamoDbContext
            .ScanAsync<OutboxMessage>(new List<Amazon.DynamoDBv2.DataModel.ScanCondition>())
            .GetRemainingAsync(cancellationToken);

        return allMessages?.Where(m => !m.IsProcessed) ?? Enumerable.Empty<OutboxMessage>();
    }

    public async Task MarkAsProcessedAsync(string messageId, CancellationToken cancellationToken = default)
    {
        var message = await _dynamoDbContext.LoadAsync<OutboxMessage>(messageId, cancellationToken);
        
        if (message != null)
        {
            message.IsProcessed = true;
            message.ProcessedAt = DateTime.UtcNow;
            await _dynamoDbContext.SaveAsync(message, cancellationToken);
        }
    }
}
