namespace Claims.Infrastructure.Auditing
{
    public interface IDbAuditWriter
    {
        Task WriteClaimAsync(string claimId, string httpRequestType, DateTime createdUtc);
        Task WriteCoverAsync(string coverId, string httpRequestType, DateTime createdUtc);
    }
}
