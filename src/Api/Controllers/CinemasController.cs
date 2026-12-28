using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CinemasController : ControllerBase
    {
        private readonly ICinemaService _cinemaService;

        public CinemasController(ICinemaService cinemaService)
        {
            _cinemaService = cinemaService;
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CinemaResponse>> PostCinema(CinemaAddRequest request, CancellationToken cancellationToken)
        {
            CinemaResponse created = await _cinemaService.AddCinema(request, cancellationToken);
            return CreatedAtAction(nameof(GetCinemaById), new {id = created.Id}, created);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CinemaResponse>> GetCinemaById(int id, CancellationToken cancellationToken)
        {
            CinemaResponse cinema = await _cinemaService.GetCinemaById(id, cancellationToken);
            return Ok(cinema);
        }
        [HttpGet]
        public async Task<ActionResult<List<CinemaResponse>>> GetAllCinemas(CancellationToken cancellationToken, [FromQuery]string? city = null, [FromQuery]bool includeInactive = false)
        {
            List<CinemaResponse> cinemas = await _cinemaService.GetAllCinemas(city, includeInactive, cancellationToken);
            return Ok(cinemas);
        }
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CinemaResponse>> UpdateCinema(int id, CinemaUpdateRequest request, CancellationToken cancellationToken)
        {
            CinemaResponse updated = await _cinemaService.UpdateCinema(id, request, cancellationToken);
            return Ok(updated);
        }
        [HttpPost("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ActivateCinema(int id, CancellationToken cancellationToken)
        {
            await _cinemaService.ActivateCinema(id, cancellationToken);
            return NoContent();
        }
        [HttpPost("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeactivateCinema(int id, CancellationToken cancellationToken)
        {
            await _cinemaService.DeactivateCinema(id, cancellationToken);
            return NoContent();
        }
    }
}
