using Claims.Application.Interfaces;
using Claims.Contracts.Claims;
using Claims.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimsService _claimsService;

        public ClaimsController(IClaimsService claimsService)
        {
            _claimsService = claimsService;
        }

        [HttpGet]
        public async Task<IEnumerable<Claim>> GetAsync()
        {
            return await _claimsService.GetAllAsync();
        }

        [HttpGet("{id}", Name = "GetClaimById")]
        public async Task<ActionResult<Claim>> GetByIdAsync(string id)
        {
            var claim = await _claimsService.GetByIdAsync(id);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpPost]
        public async Task<ActionResult<Claim>> CreateAsync([FromBody] CreateClaimRequest request)
        {
            var claim = new Claim
            {
                CoverId = request.CoverId,
                Created = request.Created,
                Name = request.Name,
                Type = request.Type,
                DamageCost = request.DamageCost
            };

            var created = await _claimsService.CreateAsync(claim);

            return CreatedAtRoute("GetClaimById", new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            await _claimsService.DeleteAsync(id);
            return NoContent();
        }
    }
}