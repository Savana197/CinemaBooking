using System;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICinemaService, CinemaService>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<ISeatTypeService, SeatTypeService>();
        services.AddScoped<IHallService, HallService>();
        services.AddScoped<IScreeningService, ScreeningService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<ISeatHoldService, SeatHoldService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
