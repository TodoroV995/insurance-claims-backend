using Claims.Application.Interfaces;
using Claims.Contracts.Claims;
using Claims.Contracts.Mappings;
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
        public async Task<IEnumerable<ClaimResponse>> GetAsync()
        {
            var claims = await _claimsService.GetAllAsync();
            return claims.Select(x => x.ToResponse());
        }

        [HttpGet("{id}", Name = "GetClaimById")]
        public async Task<ActionResult<ClaimResponse>> GetByIdAsync(string id)
        {
            var claim = await _claimsService.GetByIdAsync(id);
            if (claim == null) return NotFound();
            return Ok(claim.ToResponse());
        }

        [HttpPost]
        public async Task<ActionResult<ClaimResponse>> CreateAsync([FromBody] CreateClaimRequest request)
        {
            var entity = request.ToEntity();
            var created = await _claimsService.CreateAsync(entity);

            return CreatedAtRoute("GetClaimById", new { id = created.Id }, created.ToResponse());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            await _claimsService.DeleteAsync(id);
            return NoContent();
        }
    }
}