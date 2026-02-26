using Claims.Application.Services;
using Claims.Domain;
using Xunit;

namespace Claims.Tests.Services
{
    public class PremiumCalculatorTests
    {
        private readonly PremiumCalculator _sut = new PremiumCalculator();

        [Fact]
        public void Yacht_40_days_calculates_correctly()
        {
            var start = new DateTime(2026, 1, 1);
            var end = start.AddDays(40);

            var dayRate = 1250m * 1.10m;
            var expected = dayRate * (30m + 10m * 0.95m);

            var premium = _sut.ComputePremium(start, end, CoverType.Yacht);

            Assert.Equal(expected, premium);
        }

        [Fact]
        public void Tanker_200_days_calculates_correctly()
        {
            var start = new DateTime(2026, 1, 1);
            var end = start.AddDays(200);

            var dayRate = 1250m * 1.50m;
            var expected = dayRate * (30m + 150m * 0.98m + 20m * 0.97m);

            var premium = _sut.ComputePremium(start, end, CoverType.Tanker);

            Assert.Equal(expected, premium);
        }

        [Theory]
        [InlineData(30)]
        [InlineData(31)]
        [InlineData(180)]
        [InlineData(181)]
        public void Boundary_days_are_correct(int days)
        {
            var start = new DateTime(2026, 1, 1);
            var end = start.AddDays(days);

            var dayRate = 1250m * 1.20m; // PassengerShip
            var d1 = Math.Min(days, 30);
            var d2 = Math.Min(Math.Max(days - 30, 0), 150);
            var d3 = Math.Max(days - 180, 0);

            var expected = dayRate * d1 + dayRate * d2 * 0.98m + dayRate * d3 * 0.97m;

            var premium = _sut.ComputePremium(start, end, CoverType.PassengerShip);

            Assert.Equal(expected, premium);
        }
    }
}