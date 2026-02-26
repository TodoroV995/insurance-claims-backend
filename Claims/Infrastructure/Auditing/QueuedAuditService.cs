using Claims.Application.Interfaces;

namespace Claims.Infrastructure.Auditing
{
    public sealed class QueuedAuditService : IAuditService
    {
        private readonly IAuditQueue _queue;

        public QueuedAuditService(IAuditQueue queue) => _queue = queue;

        public Task AuditClaimAsync(string claimId, string httpRequestType)
            => _queue.EnqueueAsync(new AuditMessage
            {
                EntityType = AuditEntityType.Claim,
                EntityId = claimId,
                HttpRequestType = httpRequestType,
                CreatedUtc = DateTime.UtcNow
            }).AsTask();

        public Task AuditCoverAsync(string coverId, string httpRequestType)
            => _queue.EnqueueAsync(new AuditMessage
            {
                EntityType = AuditEntityType.Cover,
                EntityId = coverId,
                HttpRequestType = httpRequestType,
                CreatedUtc = DateTime.UtcNow
            }).AsTask();
    }
}