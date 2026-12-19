using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record CinemaAddRequest(string Name, string City, string Address)
{
    public Cinema ToCinema() => new()
    {
        Name = Name.Trim(),
        City = City.Trim(),
        Address = Address.Trim()
    };

}

public record CinemaUpdateRequest(string Name, string City, string Address)
{
    public Cinema ToCinema() => new()
    {
        Name = Name.Trim(),
        City = City.Trim(),
        Address = Address.Trim()
    };

}

public record CinemaResponse(int Id, string Name, string City, string Address, bool IsActive);

public static class CinemaResponseExtensions
{
    public static CinemaResponse ToCinemaResponse(this Cinema cinema) => new(cinema.Id, cinema.Name.Trim(), cinema.City.Trim(), cinema.Address.Trim(), cinema.IsActive);
}