using System.Threading.Channels;

namespace Claims.Infrastructure.Auditing
{
    public interface IAuditQueue
    {
        ValueTask EnqueueAsync(AuditMessage message, CancellationToken ct = default);
        ChannelReader<AuditMessage> Reader { get; }
    }
}