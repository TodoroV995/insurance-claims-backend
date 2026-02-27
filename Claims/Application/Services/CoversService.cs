using Claims.Application.Exceptions;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Services
{
    public class CoversService : ICoversService
    {
        private readonly ICoversRepository _repo;
        private readonly IAuditService _audit;
        private readonly IPremiumCalculator _premium;
        private readonly IValidator<Cover> _coverValidator;

        public CoversService(
            ICoversRepository repo,
            IAuditService audit,
            IPremiumCalculator premium,
            IValidator<Cover> coverValidator)
        {
            _repo = repo;
            _audit = audit;
            _premium = premium;
            _coverValidator = coverValidator;
        }

        public Task<List<Cover>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Cover?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public async Task<Cover> CreateAsync(Cover cover)
        {
            await _coverValidator.ValidateAndThrowAsync(cover);

            cover.Id = Guid.NewGuid().ToString();
            cover.Premium = _premium.ComputePremium(cover.StartDate, cover.EndDate, cover.Type);

            var created = await _repo.CreateAsync(cover);

            // Audit after success
            await _audit.AuditCoverAsync(created.Id, "POST");

            return created;
        }

        public async Task DeleteAsync(string id)
        {
            // 1) Verify it exists
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException("Cover", id);

            // 2) Delete first
            await _repo.DeleteAsync(id);

            // 3) Audit after delete succeeds
            await _audit.AuditCoverAsync(id, "DELETE");
        }
    }
}