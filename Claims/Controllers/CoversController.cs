using Claims.Application.Interfaces;
using Claims.Contracts.Covers;
using Claims.Contracts.Mappings;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoversController : ControllerBase
    {
        private readonly ICoversService _coversService;
        private readonly IPremiumCalculator _premiumCalculator;

        public CoversController(ICoversService coversService, IPremiumCalculator premiumCalculator)
        {
            _coversService = coversService;
            _premiumCalculator = premiumCalculator;
        }

        [HttpGet]
        public async Task<IEnumerable<CoverResponse>> GetAsync()
        {
            var covers = await _coversService.GetAllAsync();
            return covers.Select(x => x.ToResponse());
        }

        [HttpGet("{id}", Name = "GetCoverById")]
        public async Task<ActionResult<CoverResponse>> GetByIdAsync(string id)
        {
            var cover = await _coversService.GetByIdAsync(id);
            if (cover == null) return NotFound();
            return Ok(cover.ToResponse());
        }

        [HttpPost]
        public async Task<ActionResult<CoverResponse>> CreateAsync([FromBody] CreateCoverRequest request)
        {
            var entity = request.ToEntity();
            var created = await _coversService.CreateAsync(entity);

            return CreatedAtRoute("GetCoverById", new { id = created.Id }, created.ToResponse());
        }

        [HttpPost("compute")]
        public ActionResult<decimal> ComputePremium([FromBody] ComputePremiumRequest request)
        {
            var premium = _premiumCalculator.ComputePremium(request.StartDate, request.EndDate, request.Type);
            return Ok(premium);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            await _coversService.DeleteAsync(id);
            return NoContent();
        }
    }
}