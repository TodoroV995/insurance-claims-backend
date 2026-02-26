using Claims.Application.Exceptions;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Services
{
    public class ClaimsService : IClaimsService
    {
        private readonly IClaimsRepository _repo;
        private readonly IAuditService _audit;
        private readonly ICoversService _covers;

        public ClaimsService(IClaimsRepository repo, IAuditService audit, ICoversService covers)
        {
            _repo = repo;
            _audit = audit;
            _covers = covers;
        }

        public Task<List<Claim>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Claim?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public async Task<Claim> CreateAsync(Claim claim)
        {
            var errors = new Dictionary<string, string[]>();

            if (claim.DamageCost > 100_000m)
                errors["DamageCost"] = new[] { "DamageCost cannot exceed 100.000." };

            // cover must exist
            var cover = await _covers.GetByIdAsync(claim.CoverId);
            if (cover == null)
            {
                errors["CoverId"] = new[] { "Cover must exist." };
            }
            else
            {
                var claimDate = claim.Created.Date;
                var start = cover.StartDate.Date;
                var end = cover.EndDate.Date;

                if (claimDate < start || claimDate > end)
                    errors["Created"] = new[] { "Created date must be within the period of the related Cover." };
            }

            if (errors.Count > 0)
                throw new ValidationException(errors);

            claim.Id = Guid.NewGuid().ToString();
            var created = await _repo.CreateAsync(claim);
            await _audit.AuditClaimAsync(created.Id, "POST");
            return created;
        }

        public async Task DeleteAsync(string id)
        {
            await _audit.AuditClaimAsync(id, "DELETE");
            await _repo.DeleteAsync(id);
        }
    }
}