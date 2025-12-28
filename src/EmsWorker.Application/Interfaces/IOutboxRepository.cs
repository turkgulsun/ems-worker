using EmsWorker.Domain.Entities;

namespace EmsWorker.Application.Interfaces;

public interface IOutboxRepository
{
    Task<IEnumerable<OutboxMessage>> GetPendingMessagesAsync(CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(string messageId, CancellationToken cancellationToken = default);
}

