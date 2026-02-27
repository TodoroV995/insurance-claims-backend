using Claims.Application.Interfaces;
using Claims.Domain;
using System;
using System.Collections.Generic;

namespace Claims.Application.Services
{
    /// <summary>
    /// Premium calculation rules (Task 5):
    /// - Base day rate: 1250
    /// - Type multiplier:
    ///     Yacht +10%, PassengerShip +20%, Tanker +50%, Other +30%
    /// - Progressive period pricing:
    ///     First 30 days: full price
    ///     Next 150 days (days 31-180): discount
    ///     Remaining days (181+): additional discount
    ///
    /// OCP-friendly approach:
    /// - Multipliers and discount profiles are lookup tables (no switch/if branching).
    /// - Adding/adjusting pricing rules is done by extending dictionaries, not modifying core logic.
    /// </summary>
    public class PremiumCalculator : IPremiumCalculator
    {
        private const decimal BaseDayRate = 1250m;

        // Default multiplier for "other" types
        private const decimal DefaultTypeMultiplier = 1.30m;

        // Default discount profile for "other" types:
        // Tier2: pay 98% (2% discount), Tier3: pay 97% (3% total discount)
        private static readonly DiscountProfile DefaultDiscountProfile = new DiscountProfile(
            tier2Factor: 0.98m,
            tier3Factor: 0.97m
        );

        // Yacht discount profile:
        // Tier2: pay 95% (5% discount), Tier3: pay 92% (8% total discount)
        private static readonly DiscountProfile YachtDiscountProfile = new DiscountProfile(
            tier2Factor: 0.95m,
            tier3Factor: 0.92m
        );

        // Type multipliers (OCP: data-driven, no switch)
        private static readonly IReadOnlyDictionary<CoverType, decimal> TypeMultipliers =
            new Dictionary<CoverType, decimal>
            {
                { CoverType.Yacht, 1.10m },
                { CoverType.PassengerShip, 1.20m },
                { CoverType.Tanker, 1.50m },
                // Any type not listed here uses DefaultTypeMultiplier (1.30)
            };

        // Discount profiles per type (OCP: data-driven, no hard-coded Yacht-vs-others branching)
        private static readonly IReadOnlyDictionary<CoverType, DiscountProfile> DiscountProfiles =
            new Dictionary<CoverType, DiscountProfile>
            {
                { CoverType.Yacht, YachtDiscountProfile },
                // Any type not listed here uses DefaultDiscountProfile
            };

        public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
        {
            // Treat interval as [startDate, endDate) => end date is exclusive.
            var days = (endDate.Date - startDate.Date).Days;

            if (days <= 0)
                return 0m;

            var multiplier = GetTypeMultiplier(coverType);
            var dayRate = BaseDayRate * multiplier;

            // Split period into buckets
            var d1 = Math.Min(days, 30);
            var d2 = Math.Min(Math.Max(days - 30, 0), 150);
            var d3 = Math.Max(days - 180, 0);

            var discount = GetDiscountProfile(coverType);

            var total =
                dayRate * d1 +
                dayRate * d2 * discount.Tier2Factor +
                dayRate * d3 * discount.Tier3Factor;

            return total;
        }

        private static decimal GetTypeMultiplier(CoverType coverType)
        {
            decimal multiplier;
            return TypeMultipliers.TryGetValue(coverType, out multiplier)
                ? multiplier
                : DefaultTypeMultiplier;
        }

        private static DiscountProfile GetDiscountProfile(CoverType coverType)
        {
            DiscountProfile profile;
            return DiscountProfiles.TryGetValue(coverType, out profile)
                ? profile
                : DefaultDiscountProfile;
        }

        private sealed class DiscountProfile
        {
            public DiscountProfile(decimal tier2Factor, decimal tier3Factor)
            {
                Tier2Factor = tier2Factor;
                Tier3Factor = tier3Factor;
            }

            public decimal Tier2Factor { get; }
            public decimal Tier3Factor { get; }
        }
    }
}