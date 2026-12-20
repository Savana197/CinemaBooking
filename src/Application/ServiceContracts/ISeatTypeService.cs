using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface ISeatTypeService
{
    Task<List<SeatTypeResponse>> GetAllSeatTypes(CancellationToken cancellationToken = default);
    Task<SeatTypeResponse> GetSeatTypeById(int id, CancellationToken cancellationToken = default);
    Task<SeatTypeResponse> UpdateSeatType(int id, SeatTypeUpdateRequest request, CancellationToken cancellationToken = default);
}
