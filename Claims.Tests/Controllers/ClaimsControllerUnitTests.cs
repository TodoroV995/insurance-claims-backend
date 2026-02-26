using Claims.Application.Interfaces;
using Claims.Controllers;
using Claims.Contracts.Claims;
using Claims.Domain;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Claims.Tests.Controllers
{
    public class ClaimsControllerUnitTests
    {
        private sealed class FakeClaimsService : IClaimsService
        {
            public List<Claim> Claims { get; } = new List<Claim>();
            public Claim ClaimById { get; set; }
            public Claim CreatedClaimToReturn { get; set; }
            public string DeletedId { get; private set; }

            public Task<List<Claim>> GetAllAsync()
            {
                return Task.FromResult(Claims);
            }

            public Task<Claim> GetByIdAsync(string id)
            {
                return Task.FromResult(ClaimById);
            }

            public Task<Claim> CreateAsync(Claim claim)
            {
                // Simulate service behavior: return a created entity (with Id)
                if (CreatedClaimToReturn != null)
                    return Task.FromResult(CreatedClaimToReturn);

                claim.Id = claim.Id ?? "created-id";
                return Task.FromResult(claim);
            }

            public Task DeleteAsync(string id)
            {
                DeletedId = id;
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task GetAsync_ReturnsClaims_FromService()
        {
            var svc = new FakeClaimsService();
            svc.Claims.Add(new Claim { Id = "1", Name = "A" });
            svc.Claims.Add(new Claim { Id = "2", Name = "B" });

            var controller = new ClaimsController(svc);

            var result = await controller.GetAsync();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, x => x.Id == "1");
            Assert.Contains(result, x => x.Id == "2");
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotFound_Returns404()
        {
            var svc = new FakeClaimsService { ClaimById = null };
            var controller = new ClaimsController(svc);

            var result = await controller.GetByIdAsync("missing");

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateAsync_ReturnsCreatedAtRoute_WithId()
        {
            var svc = new FakeClaimsService
            {
                CreatedClaimToReturn = new Claim { Id = "123", Name = "Created" }
            };
            var controller = new ClaimsController(svc);

            var request = new CreateClaimRequest
            {
                CoverId = "cover-1",
                Created = DateTime.UtcNow,
                Name = "My Claim",
                Type = ClaimType.Fire,
                DamageCost = 50m
            };

            var actionResult = await controller.CreateAsync(request);

            var created = Assert.IsType<CreatedAtRouteResult>(actionResult.Result);
            Assert.Equal("GetClaimById", created.RouteName);
            Assert.Equal("123", created.RouteValues["id"]);

            var body = Assert.IsType<Claim>(created.Value);
            Assert.Equal("123", body.Id);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsNoContent_AndCallsService()
        {
            var svc = new FakeClaimsService();
            var controller = new ClaimsController(svc);

            var result = await controller.DeleteAsync("to-delete");

            Assert.IsType<NoContentResult>(result);
            Assert.Equal("to-delete", svc.DeletedId);
        }
    }
}