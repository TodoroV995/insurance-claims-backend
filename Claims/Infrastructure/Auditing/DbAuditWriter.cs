using Claims.Auditing;

namespace Claims.Infrastructure.Auditing
{
    public sealed class DbAuditWriter : IDbAuditWriter
    {
        private readonly AuditContext _audit;

        public DbAuditWriter(AuditContext audit) => _audit = audit;

        public async Task WriteClaimAsync(string claimId, string httpRequestType, DateTime createdUtc)
        {
            await Task.Delay(3000); // TEMP: simulate slow audit DB

            _audit.ClaimAudits.Add(new ClaimAudit
            {
                Created = createdUtc,
                HttpRequestType = httpRequestType,
                ClaimId = claimId
            });

            await _audit.SaveChangesAsync();
        }

        public async Task WriteCoverAsync(string coverId, string httpRequestType, DateTime createdUtc)
        {
            _audit.CoverAudits.Add(new CoverAudit
            {
                Created = createdUtc,
                HttpRequestType = httpRequestType,
                CoverId = coverId
            });

            await _audit.SaveChangesAsync();
        }
    }
}