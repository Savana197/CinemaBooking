using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<MovieResponse>> PostMovie(MovieAddRequest request, CancellationToken cancellationToken)
        {
            MovieResponse response = await _movieService.AddMovie(request, cancellationToken);
            return CreatedAtAction(nameof(GetMovieById), new { id = response.Id }, response);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MovieResponse>> GetMovieById(int id, CancellationToken cancellationToken)
        {
            MovieResponse response = await _movieService.GetMovieById(id, cancellationToken);
            return Ok(response);
        }
        [HttpGet]
        public async Task<ActionResult<List<MovieResponse>>> GetAllMovies(CancellationToken cancellationToken, [FromQuery]string? title = null, [FromQuery]bool includeInactive=false)
        {
            List<MovieResponse> response = await _movieService.GetAllMovies(title, includeInactive, cancellationToken);
            return Ok(response);
        }
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<MovieResponse>> UpdateMovie(int id, MovieUpdateRequest request, CancellationToken cancellationToken)
        {
            MovieResponse updated = await _movieService.UpdateMovie(id, request, cancellationToken);
            return Ok(updated);
        }
        [HttpPost("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ActivateMovie(int id, CancellationToken cancellationToken)
        {
            await _movieService.ActivateMovie(id, cancellationToken);
            return NoContent();
        }
        [HttpPost("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeactivateMovie(int id, CancellationToken cancellationToken)
        {
            await _movieService.DeactivateMovie(id, cancellationToken);
            return NoContent();
        }
    }
}
