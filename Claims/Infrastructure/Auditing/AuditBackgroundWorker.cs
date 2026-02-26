using Microsoft.Extensions.DependencyInjection;

namespace Claims.Infrastructure.Auditing
{
    public sealed class AuditBackgroundWorker : BackgroundService
    {
        private readonly IAuditQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AuditBackgroundWorker> _logger;

        public AuditBackgroundWorker(
            IAuditQueue queue,
            IServiceScopeFactory scopeFactory,
            ILogger<AuditBackgroundWorker> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var msg in _queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var writer = scope.ServiceProvider.GetRequiredService<IDbAuditWriter>();

                    if (msg.EntityType == AuditEntityType.Claim)
                        await writer.WriteClaimAsync(msg.EntityId, msg.HttpRequestType, msg.CreatedUtc);
                    else
                        await writer.WriteCoverAsync(msg.EntityId, msg.HttpRequestType, msg.CreatedUtc);

                    _logger.LogInformation("AUDIT written: {EntityType} {EntityId} {HttpRequestType} at {Time}", msg.EntityType, msg.EntityId, msg.HttpRequestType, DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    // In-memory solution: log and continue.
                    _logger.LogError(ex, "Failed to write audit event {EntityType} {EntityId}", msg.EntityType, msg.EntityId);
                }
            }
        }
    }
}