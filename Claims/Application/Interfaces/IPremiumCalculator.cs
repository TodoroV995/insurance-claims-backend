using Claims.Domain;

namespace Claims.Application.Interfaces
{
    public interface IPremiumCalculator
    {
        decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType);
    }
}