using Claims.Domain;

namespace Claims.Application.Interfaces
{
    public interface IClaimsService
    {
        Task<List<Claim>> GetAllAsync();
        Task<Claim?> GetByIdAsync(string id);
        Task<Claim> CreateAsync(Claim claim);
        Task DeleteAsync(string id);
    }
}