using System.Threading.Channels;

namespace Claims.Infrastructure.Auditing
{
    public sealed class InMemoryAuditQueue : IAuditQueue
    {
        private readonly Channel<AuditMessage> _channel;

        public InMemoryAuditQueue()
        {
            _channel = Channel.CreateBounded<AuditMessage>(new BoundedChannelOptions(1000)
            {
                FullMode = BoundedChannelFullMode.DropWrite,
                SingleReader = true,
                SingleWriter = false
            });
        }

        public ChannelReader<AuditMessage> Reader => _channel.Reader;

        public ValueTask EnqueueAsync(AuditMessage message, CancellationToken ct = default)
        {
            if (!_channel.Writer.TryWrite(message))
            {
                Console.WriteLine($"[AuditQueue] Queue full. Dropped audit message for entityId={message.EntityId}");
            }

            return ValueTask.CompletedTask;
        }
    }
}