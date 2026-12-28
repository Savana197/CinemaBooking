using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreeningsController : ControllerBase
    {
        private readonly IScreeningService _screeningService;

        public ScreeningsController(IScreeningService screeningService)
        {
            _screeningService = screeningService;
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ScreeningResponse>> PostScreening(ScreeningAddRequest request, CancellationToken cancellationToken)
        {
            ScreeningResponse response = await _screeningService.AddScreening(request, cancellationToken);
            return CreatedAtAction(nameof(GetScreeningById), new { id = response.Id }, response);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ScreeningResponse>> GetScreeningById(int id, CancellationToken cancellationToken)
        {
            ScreeningResponse response = await _screeningService.GetScreeningById(id, cancellationToken);
            return Ok(response);
        }
        [HttpGet]
        public async Task<ActionResult<List<ScreeningResponse>>> GetAllScreenings([FromQuery] int? cinemaId, [FromQuery] int? hallId, [FromQuery] int? movieId, [FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc, [FromQuery] bool includeCancelled, CancellationToken cancellationToken)
        {
            List<ScreeningResponse> response = await _screeningService.GetAllScreenings(cinemaId, hallId, movieId, fromUtc, toUtc, includeCancelled, cancellationToken);
            return Ok(response);
        }
        [HttpPost("{id:int}/cancel")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CancelScreening(int id, CancellationToken cancellationToken)
        {
            await _screeningService.CancelScreening(id, cancellationToken);
            return NoContent();
        }
        [HttpGet("{id:int}/seats")]
        public async Task<ActionResult<ScreeningSeatsResponse>> GetScreeningSeats(int id, CancellationToken cancellationToken)
        {
            ScreeningSeatsResponse response = await _screeningService.GetScreeningSeats(id, cancellationToken);
            return Ok(response);
        }
    }
}
