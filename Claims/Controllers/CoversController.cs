using Claims.Application.Interfaces;
using Claims.Contracts.Covers;
using Claims.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoversController : ControllerBase
    {
        private readonly ICoversService _coversService;

        public CoversController(ICoversService coversService)
        {
            _coversService = coversService;
        }

        [HttpGet]
        public async Task<IEnumerable<Cover>> GetAsync()
        {
            return await _coversService.GetAllAsync();
        }

        [HttpGet("{id}", Name = "GetCoverById")]
        public async Task<ActionResult<Cover>> GetByIdAsync(string id)
        {
            var cover = await _coversService.GetByIdAsync(id);
            if (cover == null) return NotFound();
            return Ok(cover);
        }

        [HttpPost]
        public async Task<ActionResult<Cover>> CreateAsync([FromBody] CreateCoverRequest request)
        {
            var cover = new Cover
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Type = request.Type
            };

            var created = await _coversService.CreateAsync(cover);

            return CreatedAtRoute("GetCoverById", new { id = created.Id }, created);
        }

        [HttpPost("compute")]
        public ActionResult<decimal> ComputePremium([FromBody] ComputePremiumRequest request)
        {
            var premium = _coversService.ComputePremium(request.StartDate, request.EndDate, request.Type);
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