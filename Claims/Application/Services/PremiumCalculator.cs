using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Services
{
    /// <summary>
    /// Premium calculation rules (Task 5):
    /// - Base day rate: 1250
    /// - Type multiplier:
    ///     Yacht +10%, PassengerShip +20%, Tanker +50%, Other +30%
    /// - Progressive period pricing:
    ///     First 30 days: full price
    ///     Next 150 days (days 31-180): discount (Yacht 5%, others 2%)
    ///     Remaining days (181+): "additional" discount => Yacht total 8%, others total 3%
    ///
    /// Why this implementation:
    /// - The previous implementation typically looped per day and had multiple non-exclusive if statements,
    ///   which caused the same day to be charged multiple times (bugs).
    /// - Bucket-based math is simpler, more readable, and avoids off-by-one errors.
    /// </summary>
    public class PremiumCalculator : IPremiumCalculator
    {
        private const decimal BaseDayRate = 1250m;

        public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
        {
            // Day counting decision:
            // We currently treat the interval as [startDate, endDate) => end date is exclusive.
            // This is a common approach in .NET (similar to how TimeSpan.Days naturally behaves),
            // and it matches many systems where "start=Jan1 end=Jan2" means 1 day.
            //
            // If your domain expects endDate INCLUSIVE, change to:
            // var days = (endDate.Date - startDate.Date).Days + 1;
            var days = (endDate.Date - startDate.Date).Days;

            if (days <= 0)
                return 0m;

            // "Base cost" per day depends on the cover type.
            var multiplier = GetTypeMultiplier(coverType);
            var dayRate = BaseDayRate * multiplier;

            // Split the period into pricing buckets:
            // d1: days 1-30
            // d2: days 31-180 (150 days max)
            // d3: day 181+ (whatever remains)
            var d1 = Min(days, 30);
            var d2 = Min(Max(days - 30, 0), 150);
            var d3 = Max(days - 180, 0);

            // Discounts:
            // Tier2: Yacht 5%, others 2%
            var tier2Factor = (coverType == CoverType.Yacht) ? 0.95m : 0.98m;

            // Tier3: "additional discount" means total discount becomes:
            // Yacht: 5% + 3% = 8% => pay 92% => 0.92
            // Others: 2% + 1% = 3% => pay 97% => 0.97
            var tier3Factor = (coverType == CoverType.Yacht) ? 0.92m : 0.97m;

            // Total premium is sum of each bucket cost.
            var total =
                dayRate * d1 +
                dayRate * d2 * tier2Factor +
                dayRate * d3 * tier3Factor;

            return total;
        }

        private static decimal GetTypeMultiplier(CoverType coverType)
        {
            switch (coverType)
            {
                case CoverType.Yacht:
                    return 1.10m;

                case CoverType.PassengerShip:
                    return 1.20m;

                case CoverType.Tanker:
                    return 1.50m;

                default:
                    // All other types
                    return 1.30m;
            }
        }

        private static int Min(int a, int b) => a < b ? a : b;
        private static int Max(int a, int b) => a > b ? a : b;
    }
}