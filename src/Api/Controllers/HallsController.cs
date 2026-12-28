using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HallsController : ControllerBase
    {
        private readonly IHallService _hallService;

        public HallsController(IHallService hallService)
        {
            _hallService = hallService;
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HallResponse>> PostHall(HallAddRequest request, CancellationToken cancellationToken)
        {
            HallResponse response = await _hallService.AddHall(request, cancellationToken);
            return CreatedAtAction(nameof(GetHallById), new {id = response.Id}, response);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<HallResponse>> GetHallById(int id, CancellationToken cancellationToken)
        {
            HallResponse response = await _hallService.GetHallById(id, cancellationToken);
            return Ok(response);
        }
        [HttpGet]
        public async Task<ActionResult<List<HallSummaryResponse>>> GetAllHalls([FromQuery] int cinemaId, [FromQuery] bool includeInactive, CancellationToken cancellationToken)
        {
            List<HallSummaryResponse> response = await _hallService.GetAllHalls(cinemaId, includeInactive,  cancellationToken);
            return Ok(response);
        }
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HallSummaryResponse>> UpdateHallName(int id, HallUpdateNameRequest request, CancellationToken cancellationToken)
        {
            HallSummaryResponse response = await _hallService.UpdateHallName(id, request, cancellationToken);
            return Ok(response);
        }
        [HttpPost("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ActivateHall(int id, CancellationToken cancellationToken)
        {
            await _hallService.ActivateHall(id, cancellationToken);
            return NoContent();
        }
        [HttpPost("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeactivateHall(int id, CancellationToken cancellationToken)
        {
            await _hallService.DeactivateHall(id, cancellationToken);
            return NoContent();
        }
    }
}
