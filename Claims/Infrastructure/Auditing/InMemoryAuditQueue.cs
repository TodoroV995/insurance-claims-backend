using System.Threading.Channels;

namespace Claims.Infrastructure.Auditing
{
    public sealed class InMemoryAuditQueue : IAuditQueue
    {
        private readonly Channel<AuditMessage> _channel;

        public InMemoryAuditQueue()
        {
            // Bounded = backpressure (prevents memory blow-up under load)
            _channel = Channel.CreateBounded<AuditMessage>(new BoundedChannelOptions(1000)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            });
        }

        public ChannelReader<AuditMessage> Reader => _channel.Reader;

        public ValueTask EnqueueAsync(AuditMessage message, CancellationToken ct = default)
            => _channel.Writer.WriteAsync(message, ct);
    }
}