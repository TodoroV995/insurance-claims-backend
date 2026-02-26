namespace Claims.Application.Interfaces
{
    public interface IAuditService
    {
        Task AuditClaimAsync(string claimId, string httpRequestType);
        Task AuditCoverAsync(string coverId, string httpRequestType);
    }
}