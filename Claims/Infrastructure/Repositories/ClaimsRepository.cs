using Claims.Application.Interfaces;
using Claims.Domain;
using Claims.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Repositories
{
    public class ClaimsRepository : IClaimsRepository
    {
        private readonly ClaimsDbContext _db;

        public ClaimsRepository(ClaimsDbContext db) => _db = db;

        public Task<List<Claim>> GetAllAsync() =>
            _db.Claims.ToListAsync();

        public Task<Claim?> GetByIdAsync(string id) =>
            _db.Claims.SingleOrDefaultAsync(x => x.Id == id);

        public async Task<Claim> CreateAsync(Claim claim)
        {
            _db.Claims.Add(claim);
            await _db.SaveChangesAsync();
            return claim;
        }

        public async Task DeleteAsync(string id)
        {
            var claim = await GetByIdAsync(id);
            if (claim == null) return;

            _db.Claims.Remove(claim);
            await _db.SaveChangesAsync();
        }
    }
}