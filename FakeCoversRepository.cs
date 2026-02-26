using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Tests.Fakes
{
    public sealed class FakeCoversRepository : ICoversRepository
    {
        private readonly List<Cover> _covers = new List<Cover>();

        public Task<List<Cover>> GetAllAsync() => Task.FromResult(_covers.ToList());

        public Task<Cover?> GetByIdAsync(string id) => Task.FromResult(_covers.FirstOrDefault(x => x.Id == id));

        public Task<Cover> CreateAsync(Cover cover)
        {
            _covers.Add(cover);
            return Task.FromResult(cover);
        }

        public Task DeleteAsync(string id)
        {
            _covers.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }
}