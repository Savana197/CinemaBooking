using CinemaBooking.Application.DTO;
using CinemaBooking.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatTypesController : ControllerBase
    {
        private readonly ISeatTypeService _seatTypeService;

        public SeatTypesController(ISeatTypeService seatTypeService)
        {
            _seatTypeService = seatTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SeatTypeResponse>>> GetAllSeatTypes(CancellationToken cancellationToken)
        {
            List<SeatTypeResponse> response = await _seatTypeService.GetAllSeatTypes(cancellationToken);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SeatTypeResponse>> GetSeatTypeById(int id, CancellationToken cancellationToken)
        {
            SeatTypeResponse response = await _seatTypeService.GetSeatTypeById(id, cancellationToken);
            return Ok(response);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SeatTypeResponse>> UpdateSeatType(int id, SeatTypeUpdateRequest request, CancellationToken cancellationToken)
        {
            SeatTypeResponse response = await _seatTypeService.UpdateSeatType(id, request, cancellationToken);
            return Ok(response);
        }
    }
}
