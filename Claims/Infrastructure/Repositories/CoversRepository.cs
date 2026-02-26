using Claims.Application.Interfaces;
using Claims.Domain;
using Claims.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Repositories
{
    public class CoversRepository : ICoversRepository
    {
        private readonly ClaimsDbContext _db;

        public CoversRepository(ClaimsDbContext db) => _db = db;

        public Task<List<Cover>> GetAllAsync() =>
            _db.Covers.ToListAsync();

        public Task<Cover?> GetByIdAsync(string id) =>
            _db.Covers.SingleOrDefaultAsync(x => x.Id == id);

        public async Task<Cover> CreateAsync(Cover cover)
        {
            _db.Covers.Add(cover);
            await _db.SaveChangesAsync();
            return cover;
        }

        public async Task DeleteAsync(string id)
        {
            var cover = await GetByIdAsync(id);
            if (cover == null) return;

            _db.Covers.Remove(cover);
            await _db.SaveChangesAsync();
        }
    }
}