using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<BookingResponse>> PostBooking(BookingAddRequest request, CancellationToken cancellationToken)
        {
            BookingResponse response = await _bookingService.CreateBooking(request, cancellationToken);
            return CreatedAtAction(nameof(GetBookingById), new {id = response.Id}, response);
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<BookingResponse>>> GetBookings(CancellationToken cancellationToken)
        {
            List<BookingResponse> response = await _bookingService.GetBookings(cancellationToken);
            return Ok(response);
        }
        [HttpGet("{id:Guid}")]
        [Authorize]
        public async Task<ActionResult<BookingResponse>> GetBookingById(Guid id, CancellationToken cancellationToken)
        {
            BookingResponse response = await _bookingService.GetBookingById(id, cancellationToken);
            return Ok(response);
        }
    }
}
