using Claims.Application.Interfaces;
using Claims.Domain;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Claims.Tests.Fakes
{
    public sealed class FakeClaimsRepository : IClaimsRepository
    {
        private readonly List<Claim> _claims = new List<Claim>();

        public Task<List<Claim>> GetAllAsync() => Task.FromResult(_claims.ToList());

        public Task<Claim?> GetByIdAsync(string id) => Task.FromResult(_claims.FirstOrDefault(x => x.Id == id));

        public Task<Claim> CreateAsync(Claim claim)
        {
            _claims.Add(claim);
            return Task.FromResult(claim);
        }

        public Task DeleteAsync(string id)
        {
            _claims.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }
}