using System.Threading.Tasks;
using Claims.Application.Interfaces;

namespace Claims.Tests.Fakes
{
    public sealed class FakeAuditService : IAuditService
    {
        public Task AuditClaimAsync(string claimId, string action) => Task.CompletedTask;
        public Task AuditCoverAsync(string coverId, string action) => Task.CompletedTask;
    }
}