using Claims.Domain;

namespace Claims.Application.Interfaces
{
    public interface ICoversService
    {
        Task<List<Cover>> GetAllAsync();
        Task<Cover?> GetByIdAsync(string id);
        Task<Cover> CreateAsync(Cover cover);
        Task DeleteAsync(string id);

        decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType);
    }
}