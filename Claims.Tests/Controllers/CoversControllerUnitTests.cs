using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            public Cover? CoverById { get; set; }
            public Cover? CreatedCoverToReturn { get; set; }
            public string? DeletedId { get; private set; }

            public Task<List<Cover>> GetAllAsync() => Task.FromResult(Covers);

            public Task<Cover?> GetByIdAsync(string id) => Task.FromResult(CoverById);

            public Task<Cover> CreateAsync(Cover cover)
            {
                if (CreatedCoverToReturn != null)
                    return Task.FromResult(CreatedCoverToReturn);

                cover.Id = string.IsNullOrWhiteSpace(cover.Id) ? "created-cover-id" : cover.Id;
                return Task.FromResult(cover);
            }

            public Task DeleteAsync(string id)
            {
                DeletedId = id;
                return Task.CompletedTask;
            }
        }

        private sealed class FakePremiumCalculator : IPremiumCalculator
        {
            public decimal PremiumToReturn { get; set; } = 999m;

            public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
                => PremiumToReturn;
        }

        [Fact]
        public async Task GetAsync_ReturnsCoverResponses()
        {
            var svc = new FakeCoversService();
            var premium = new FakePremiumCalculator();

            svc.Covers.Add(new Cover { Id = "1", Type = CoverType.PassengerShip, StartDate = DateTime.UtcNow.Date, EndDate = DateTime.UtcNow.Date.AddDays(1), Premium = 10m });
            svc.Covers.Add(new Cover { Id = "2", Type = CoverType.Tanker, StartDate = DateTime.UtcNow.Date, EndDate = DateTime.UtcNow.Date.AddDays(2), Premium = 20m });

            var controller = new CoversController(svc, premium);

            var result = await controller.GetAsync();

            var list = result.ToList();
            Assert.Equal(2, list.Count);
            Assert.All(list, x => Assert.IsType<CoverResponse>(x));
            Assert.Contains(list, x => x.Id == "1");
            Assert.Contains(list, x => x.Id == "2");
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotFound_Returns404()
        {
            var svc = new FakeCoversService { CoverById = null };
            var premium = new FakePremiumCalculator();
            var controller = new CoversController(svc, premium);

            var result = await controller.GetByIdAsync("missing");

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenFound_ReturnsCoverResponse()
        {
            var svc = new FakeCoversService
            {
                CoverById = new Cover { Id = "c-1", Type = CoverType.Yacht, StartDate = DateTime.UtcNow.Date, EndDate = DateTime.UtcNow.Date.AddDays(10), Premium = 123m }
            };
            var premium = new FakePremiumCalculator();
            var controller = new CoversController(svc, premium);

            var result = await controller.GetByIdAsync("c-1");

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var body = Assert.IsType<CoverResponse>(ok.Value);
            Assert.Equal("c-1", body.Id);
        }

        [Fact]
        public async Task CreateAsync_UsesCreateCoverRequest_AndReturnsCoverResponse()
        {
            var svc = new FakeCoversService
            {
                CreatedCoverToReturn = new Cover { Id = "c-123", Type = CoverType.Yacht, StartDate = DateTime.UtcNow.Date.AddDays(1), EndDate = DateTime.UtcNow.Date.AddDays(2), Premium = 555m }
            };
            var premium = new FakePremiumCalculator();
            var controller = new CoversController(svc, premium);

            // ✅ IMPORTANT: use CreateCoverRequest (NOT CoverResponse)
            var request = new CreateCoverRequest
            {
                StartDate = DateTime.UtcNow.Date.AddDays(1),
                EndDate = DateTime.UtcNow.Date.AddDays(10),
                Type = CoverType.Yacht
            };

            var actionResult = await controller.CreateAsync(request);

            var created = Assert.IsType<CreatedAtRouteResult>(actionResult.Result);
            Assert.Equal("GetCoverById", created.RouteName);
            Assert.Equal("c-123", created.RouteValues?["id"]);

            var body = Assert.IsType<CoverResponse>(created.Value);
            Assert.Equal("c-123", body.Id);
            Assert.Equal(555m, body.Premium);
        }

        [Fact]
        public void ComputePremium_ReturnsOk_WithDecimal()
        {
            var svc = new FakeCoversService();
            var premium = new FakePremiumCalculator { PremiumToReturn = 777m };
            var controller = new CoversController(svc, premium);

            var request = new ComputePremiumRequest
            {
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddDays(5),
                Type = CoverType.Yacht
            };

            var result = controller.ComputePremium(request);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(777m, (decimal)ok.Value);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsNoContent_AndCallsService()
        {
            var svc = new FakeCoversService();
            var premium = new FakePremiumCalculator();
            var controller = new CoversController(svc, premium);

            var result = await controller.DeleteAsync("to-delete");

            Assert.IsType<NoContentResult>(result);
            Assert.Equal("to-delete", svc.DeletedId);
        }
    }
}