using System;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Tests.Fakes
{
    public sealed class FakePremiumCalculator : IPremiumCalculator
    {
        public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType) => 0m;
    }
}