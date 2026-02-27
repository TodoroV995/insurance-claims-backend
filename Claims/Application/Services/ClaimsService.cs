using Claims.Application.Exceptions;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Services
{
    public class ClaimsService : IClaimsService
    {
        private readonly IClaimsRepository _repo;
        private readonly IAuditService _audit;
        private readonly IValidator<Claim> _claimValidator;

        public ClaimsService(IClaimsRepository repo, IAuditService audit, IValidator<Claim> claimValidator)
        {
            _repo = repo;
            _audit = audit;
            _claimValidator = claimValidator;
        }

        public Task<List<Claim>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Claim?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public async Task<Claim> CreateAsync(Claim claim)
        {
            await _claimValidator.ValidateAndThrowAsync(claim);

            claim.Id = Guid.NewGuid().ToString();
            var created = await _repo.CreateAsync(claim);

            // Audit after success
            await _audit.AuditClaimAsync(created.Id, "POST");

            return created;
        }

        public async Task DeleteAsync(string id)
        {
            // 1) Verify it exists
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException("Claim", id);

            // 2) Delete first
            await _repo.DeleteAsync(id);

            // 3) Audit after delete succeeds (prevents phantom audit records)
            await _audit.AuditClaimAsync(id, "DELETE");
        }
    }
}