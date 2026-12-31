using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface ISeatHoldService
{
    Task<HoldResponse> HoldSeats(HoldAddRequest request, CancellationToken cancellationToken);
    Task ReleaseHold(Guid id, CancellationToken cancellationToken);
    
}
