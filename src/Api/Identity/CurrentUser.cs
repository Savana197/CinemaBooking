using System.Security.Claims;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.ServiceContracts;

namespace CinemaBooking.Api.Identity;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }   
    public Guid CurrentUserId()
    {
        string idString = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedException("User is unauthenticated");
        return Guid.Parse(idString);
    }
}
