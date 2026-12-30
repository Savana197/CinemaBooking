using System;

namespace CinemaBooking.Application.ServiceContracts;

public interface ICurrentUser
{
    Guid CurrentUserId();
}
