using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            public Claim? ClaimById { get; set; }
            public Claim? CreatedClaimToReturn { get; set; }
            public string? DeletedId { get; private set; }

            public Task<List<Claim>> GetAllAsync() => Task.FromResult(Claims);

            public Task<Claim?> GetByIdAsync(string id) => Task.FromResult(ClaimById);

            public Task<Claim> CreateAsync(Claim claim)
            {
                if (CreatedClaimToReturn != null)
                    return Task.FromResult(CreatedClaimToReturn);

                claim.Id = string.IsNullOrWhiteSpace(claim.Id) ? "created-claim-id" : claim.Id;
                return Task.FromResult(claim);
            }

            public Task DeleteAsync(string id)
            {
                DeletedId = id;
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task GetAsync_ReturnsClaimResponses()
        {
            var svc = new FakeClaimsService();
            svc.Claims.Add(new Claim { Id = "1", CoverId = "c1", Created = DateTime.UtcNow.Date, Name = "A", Type = ClaimType.Fire, DamageCost = 10m });
            svc.Claims.Add(new Claim { Id = "2", CoverId = "c2", Created = DateTime.UtcNow.Date, Name = "B", Type = ClaimType.BadWeather, DamageCost = 20m });

            var controller = new ClaimsController(svc);

            var result = await controller.GetAsync();

            var list = result.ToList();
            Assert.Equal(2, list.Count);
            Assert.All(list, x => Assert.IsType<ClaimResponse>(x));
            Assert.Contains(list, x => x.Id == "1");
            Assert.Contains(list, x => x.Id == "2");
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
        public async Task GetByIdAsync_WhenFound_ReturnsClaimResponse()
        {
            var svc = new FakeClaimsService
            {
                ClaimById = new Claim { Id = "cl-1", CoverId = "c1", Created = DateTime.UtcNow.Date, Name = "X", Type = ClaimType.Fire, DamageCost = 99m }
            };
            var controller = new ClaimsController(svc);

            var result = await controller.GetByIdAsync("cl-1");

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var body = Assert.IsType<ClaimResponse>(ok.Value);
            Assert.Equal("cl-1", body.Id);
        }

        [Fact]
        public async Task CreateAsync_UsesCreateClaimRequest_AndReturnsClaimResponse()
        {
            var svc = new FakeClaimsService
            {
                CreatedClaimToReturn = new Claim { Id = "cl-123", CoverId = "c-9", Created = DateTime.UtcNow.Date, Name = "Test", Type = ClaimType.Fire, DamageCost = 500m }
            };
            var controller = new ClaimsController(svc);

            // ✅ IMPORTANT: use CreateClaimRequest (NOT ClaimResponse)
            var request = new CreateClaimRequest
            {
                CoverId = "c-9",
                Created = DateTime.UtcNow.Date,
                Name = "Test",
                Type = ClaimType.Fire,
                DamageCost = 500m
            };

            var actionResult = await controller.CreateAsync(request);

            var created = Assert.IsType<CreatedAtRouteResult>(actionResult.Result);
            Assert.Equal("GetClaimById", created.RouteName);
            Assert.Equal("cl-123", created.RouteValues?["id"]);

            var body = Assert.IsType<ClaimResponse>(created.Value);
            Assert.Equal("cl-123", body.Id);
            Assert.Equal("c-9", body.CoverId);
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