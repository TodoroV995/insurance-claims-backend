using Claims.Application.Exceptions;
using Claims.Application.Services;
using Claims.Application.Validation;
using Claims.Domain;
using Claims.Tests.Fakes;
using Xunit;

namespace Claims.Tests.Services
{
    public class CoversServiceValidationTests
    {
        private readonly CoversService _svc;

        public CoversServiceValidationTests()
        {
            var repo = new FakeCoversRepository();
            var audit = new FakeAuditService();
            var premium = new FakePremiumCalculator();
            var validator = new CoverValidator();

            _svc = new CoversService(repo, audit, premium, validator);
        }

        [Fact]
        public async Task CreateCover_StartDateInPast_ThrowsValidationException()
        {
            var cover = new Cover
            {
                StartDate = DateTime.UtcNow.Date.AddDays(-1),
                EndDate = DateTime.UtcNow.Date.AddDays(10),
                Type = CoverType.Yacht
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _svc.CreateAsync(cover));
            TestAssert.HasError(ex, "StartDate", "cannot be in the past");
        }

        [Fact]
        public async Task CreateCover_PeriodOver1Year_ThrowsValidationException()
        {
            var cover = new Cover
            {
                StartDate = DateTime.UtcNow.Date.AddDays(1),
                EndDate = DateTime.UtcNow.Date.AddDays(1 + 366),
                Type = CoverType.Tanker
            };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _svc.CreateAsync(cover));
            TestAssert.HasError(ex, "Period", "cannot exceed 1 year");
        }
    }
}