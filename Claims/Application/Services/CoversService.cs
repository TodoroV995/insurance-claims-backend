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

        public CoversService(ICoversRepository repo, IAuditService audit, IPremiumCalculator premium)
        {
            _repo = repo;
            _audit = audit;
            _premium = premium;
        }

        public Task<List<Cover>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Cover?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
            => _premium.ComputePremium(startDate, endDate, coverType);

        public async Task<Cover> CreateAsync(Cover cover)
        {
            var errors = new Dictionary<string, string[]>();

            var today = DateTime.UtcNow.Date;
            var start = cover.StartDate.Date;
            var end = cover.EndDate.Date;

            if (start < today)
                errors["StartDate"] = new[] { "StartDate cannot be in the past." };

            if (end < start)
                errors["EndDate"] = new[] { "EndDate must be on/after StartDate." };

            var totalDays = (end - start).TotalDays;
            if (totalDays > 365)
                errors["Period"] = new[] { "Total insurance period cannot exceed 1 year." };

            if (errors.Count > 0)
                throw new ValidationException(errors);
            cover.Id = Guid.NewGuid().ToString();
            cover.Premium = _premium.ComputePremium(cover.StartDate, cover.EndDate, cover.Type);

            var created = await _repo.CreateAsync(cover);
            await _audit.AuditCoverAsync(created.Id, "POST");
            return created;
        }

        public async Task DeleteAsync(string id)
        {
            await _audit.AuditCoverAsync(id, "DELETE");
            await _repo.DeleteAsync(id);
        }
    }
}