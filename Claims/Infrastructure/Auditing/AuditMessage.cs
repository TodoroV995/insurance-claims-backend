namespace Claims.Infrastructure.Auditing
{
    public enum AuditEntityType { Claim, Cover }

    public sealed class AuditMessage
    {
        public AuditEntityType EntityType { get; init; }
        public string EntityId { get; init; } = default!;
        public string HttpRequestType { get; init; } = default!;
        public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
    }
}