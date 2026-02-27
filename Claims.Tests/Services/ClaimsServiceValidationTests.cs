using Claims.Application.Exceptions;
using Claims.Application.Services;
using Claims.Application.Validation;
using Claims.Domain;
using Claims.Tests.Fakes;
using Xunit;

namespace Claims.Tests.Services
{
    public class ClaimsServiceValidationTests
    {
        private readonly FakeClaimsRepository _claimsRepo;
        private readonly FakeCoversRepository _coversRepo;
        private readonly ClaimsService _claimsService;
        private readonly CoversService _coversService;

        public ClaimsServiceValidationTests()
        {
            _claimsRepo = new FakeClaimsRepository();
            _coversRepo = new FakeCoversRepository();

            var audit = new FakeAuditService();
            var premium = new FakePremiumCalculator();

            var coverValidator = new CoverValidator();
            _coversService = new CoversService(_coversRepo, audit, premium, coverValidator);

            var claimValidator = new ClaimValidator(_coversRepo);
            _claimsService = new ClaimsService(_claimsRepo, audit, claimValidator);
        }

        [Fact]
        public async Task CreateClaim_DamageCostOverLimit_ThrowsValidationException()
        {
            var claim = new Claim
            {
                CoverId = "does-not-matter",
                Created = DateTime.UtcNow.Date,
                DamageCost = 100_001m,
                Type = ClaimType.Fire,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "DamageCost", "cannot exceed");
        }

        [Fact]
        public async Task CreateClaim_CoverMissing_ThrowsValidationException()
        {
            var claim = new Claim
            {
                CoverId = "missing",
                Created = DateTime.UtcNow.Date,
                DamageCost = 10m,
                Type = ClaimType.BadWeather,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "CoverId", "must exist");
        }

        [Fact]
        public async Task CreateClaim_CreatedOutsideCoverPeriod_ThrowsValidationException()
        {
            var cover = await _coversService.CreateAsync(new Cover
            {
                StartDate = DateTime.UtcNow.Date.AddDays(1),
                EndDate = DateTime.UtcNow.Date.AddDays(10),
                Type = CoverType.Yacht
            });

            var claim = new Claim
            {
                CoverId = cover.Id,
                Created = DateTime.UtcNow.Date, // outside (before start)
                DamageCost = 10m,
                Type = ClaimType.Grounding,
                Name = "Test"
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _claimsService.CreateAsync(claim));
            TestAssert.HasError(ex, "Created", "within the period");
        }
    }
}