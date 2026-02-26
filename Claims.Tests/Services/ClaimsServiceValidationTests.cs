using Claims.Application.Exceptions;
using Claims.Application.Services;
using Claims.Domain;
using Claims.Tests.Fakes;
using Xunit;

namespace Claims.Tests.Services
{
    public class ClaimsServiceValidationTests
    {
        [Fact]
        public async Task CreateClaim_DamageCostOverLimit_ThrowsValidationException()
        {
            var claimsRepo = new FakeClaimsRepository();
            var coversRepo = new FakeCoversRepository();
            var audit = new FakeAuditService();
            var premium = new FakePremiumCalculator();

            var coversService = new CoversService(coversRepo, audit, premium);
            var claimsService = new ClaimsService(claimsRepo, audit, coversService);

            var claim = new Claim
            {
                CoverId = "does-not-matter",
                Created = DateTime.UtcNow.Date,
                DamageCost = 100_001m,
                Type = ClaimType.Fire,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "DamageCost", "cannot exceed");
            //await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
        }

        [Fact]
        public async Task CreateClaim_CoverMissing_ThrowsValidationException()
        {
            var claimsRepo = new FakeClaimsRepository();
            var coversRepo = new FakeCoversRepository();
            var audit = new FakeAuditService();
            var premium = new FakePremiumCalculator();

            var coversService = new CoversService(coversRepo, audit, premium);
            var claimsService = new ClaimsService(claimsRepo, audit, coversService);

            var claim = new Claim
            {
                CoverId = "missing",
                Created = DateTime.UtcNow.Date,
                DamageCost = 10m,
                Type = ClaimType.BadWeather,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "CoverId", "must exist");
            //await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
        }

        [Fact]
        public async Task CreateClaim_CreatedOutsideCoverPeriod_ThrowsValidationException()
        {
            var claimsRepo = new FakeClaimsRepository();
            var coversRepo = new FakeCoversRepository();
            var audit = new FakeAuditService();
            var premium = new FakePremiumCalculator();

            var coversService = new CoversService(coversRepo, audit, premium);

            // Create a valid cover through service (so Id is assigned)
            var cover = await coversService.CreateAsync(new Cover
            {
                StartDate = DateTime.UtcNow.Date.AddDays(1),
                EndDate = DateTime.UtcNow.Date.AddDays(10),
                Type = CoverType.Yacht
            });

            var claimsService = new ClaimsService(claimsRepo, audit, coversService);

            var claim = new Claim
            {
                CoverId = cover.Id,
                Created = DateTime.UtcNow.Date, // outside (before start)
                DamageCost = 10m,
                Type = ClaimType.Grounding,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "Created", "within the period");
            //await Assert.ThrowsAsync<ValidationException>(() => claimsService.CreateAsync(claim));
        }
    }
}