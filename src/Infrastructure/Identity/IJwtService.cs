using System;

namespace CinemaBooking.Infrastructure.Identity;

public interface IJwtService
{
    JwtToken CreateJwt(AppUser user, IEnumerable<string> roles);
}
