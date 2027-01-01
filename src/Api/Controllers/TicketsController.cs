using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }
        [HttpPost("check-in")]
        [Authorize(Roles = "Worker,Admin")]
        public async Task<ActionResult<TicketCheckInResponse>> CheckIn(TicketCheckInRequest request, CancellationToken cancellationToken)
        {
            TicketCheckInResponse response = await _ticketService.CheckIn(request, cancellationToken);
            return Ok(response);
        }
    }
}
