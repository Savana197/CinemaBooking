using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class HoldsController : ControllerBase
    {
        private readonly ISeatHoldService _seatHoldService;

        public HoldsController(ISeatHoldService seatHoldService)
        {
            _seatHoldService = seatHoldService;
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<HoldResponse>> PostHold(HoldAddRequest request, CancellationToken cancellationToken)
        {
            HoldResponse response = await _seatHoldService.HoldSeats(request, cancellationToken);
            return Ok(response);
        }
        [HttpDelete("{id:guid}")]
        [Authorize]
        public async Task<ActionResult> DeleteHold(Guid id, CancellationToken cancellationToken)
        {
            await _seatHoldService.ReleaseHold(id, cancellationToken);
            return NoContent();
        }
    }
}
