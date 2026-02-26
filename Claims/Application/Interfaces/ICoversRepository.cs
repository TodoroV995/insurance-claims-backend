using Claims.Domain;

namespace Claims.Application.Interfaces
{
    public interface ICoversRepository
    {
        Task<List<Cover>> GetAllAsync();
        Task<Cover?> GetByIdAsync(string id);
        Task<Cover> CreateAsync(Cover cover);
        Task DeleteAsync(string id);
    }
}