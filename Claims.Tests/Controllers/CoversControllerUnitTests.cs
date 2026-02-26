using Claims.Application.Interfaces;
using Claims.Controllers;
using Claims.Contracts.Covers;
using Claims.Domain;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Claims.Tests.Controllers
{
    public class CoversControllerUnitTests
    {
        private sealed class FakeCoversService : ICoversService
        {
            public List<Cover> Covers { get; } = new List<Cover>();
            public Cover CoverById { get; set; }
            public Cover CreatedCoverToReturn { get; set; }
            public string DeletedId { get; private set; }

            public decimal PremiumToReturn { get; set; } = 123.45m;

            public Task<List<Cover>> GetAllAsync()
            {
                return Task.FromResult(Covers);
            }

            public Task<Cover> GetByIdAsync(string id)
            {
                return Task.FromResult(CoverById);
            }

            public Task<Cover> CreateAsync(Cover cover)
            {
                if (CreatedCoverToReturn != null)
                    return Task.FromResult(CreatedCoverToReturn);

                cover.Id = cover.Id ?? "created-cover-id";
                return Task.FromResult(cover);
            }

            public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
            {
                return PremiumToReturn;
            }

            public Task DeleteAsync(string id)
            {
                DeletedId = id;
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task GetAsync_ReturnsCovers_FromService()
        {
            var svc = new FakeCoversService();
            svc.Covers.Add(new Cover { Id = "1", Type = CoverType.PassengerShip });
            svc.Covers.Add(new Cover { Id = "2", Type = CoverType.ContainerShip });

            var controller = new CoversController(svc);

            var result = await controller.GetAsync();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, x => x.Id == "1");
            Assert.Contains(result, x => x.Id == "2");
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotFound_Returns404()
        {
            var svc = new FakeCoversService { CoverById = null };
            var controller = new CoversController(svc);

            var result = await controller.GetByIdAsync("missing");

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateAsync_ReturnsCreatedAtRoute_WithId()
        {
            var svc = new FakeCoversService
            {
                CreatedCoverToReturn = new Cover { Id = "c-123", Type = CoverType.Yacht }
            };
            var controller = new CoversController(svc);

            var request = new CreateCoverRequest
            {
                StartDate = DateTime.UtcNow.Date.AddDays(1),
                EndDate = DateTime.UtcNow.Date.AddDays(10),
                Type = CoverType.Yacht
            };

            var actionResult = await controller.CreateAsync(request);

            var created = Assert.IsType<CreatedAtRouteResult>(actionResult.Result);
            Assert.Equal("GetCoverById", created.RouteName);
            Assert.Equal("c-123", created.RouteValues["id"]);

            var body = Assert.IsType<Cover>(created.Value);
            Assert.Equal("c-123", body.Id);
        }

        [Fact]
        public void ComputePremium_ReturnsOk_WithPremiumValue()
        {
            var svc = new FakeCoversService { PremiumToReturn = 999m };
            var controller = new CoversController(svc);

            var request = new ComputePremiumRequest
            {
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddDays(5),
                Type = CoverType.Yacht
            };

            var result = controller.ComputePremium(request);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(999m, (decimal)ok.Value);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsNoContent_AndCallsService()
        {
            var svc = new FakeCoversService();
            var controller = new CoversController(svc);

            var result = await controller.DeleteAsync("to-delete");

            Assert.IsType<NoContentResult>(result);
            Assert.Equal("to-delete", svc.DeletedId);
        }
    }
}