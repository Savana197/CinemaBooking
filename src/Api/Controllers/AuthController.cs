using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            AuthResponse response = await _authService.Register(request, cancellationToken);
            return Ok(response);
        }
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            AuthResponse response = await _authService.Login(request, cancellationToken);
            return Ok(response);
        }
        [HttpPost("workers")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RegisterWorker(RegisterRequest request, CancellationToken cancellationToken)
        {
            await _authService.RegisterWorker(request, cancellationToken);
            return NoContent();
        }
    }
}
