using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaBooking.Tests.IntegrationTests;

public class TicketsControllerIntegrationTest : IntegrationTestBase
{
    public TicketsControllerIntegrationTest(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task CheckIn_SameTicketTwiceAtOnce_OnlyOneSucceeds()
    {
        //Arrange
        var (screeningId, request) = await BuyTicketAsync("checkin-buyer@test.com");
        await MoveScreeningCloserAsync(screeningId);
        HttpClient worker = await _factory.CreateWorkerClientAsync("worker1@test.com");

        //Act
        HttpResponseMessage[] responses = await Task.WhenAll(
            worker.PostAsJsonAsync("/api/tickets/check-in", request),
            worker.PostAsJsonAsync("/api/tickets/check-in", request));

        //Assert
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task CheckIn_TooEarly_ReturnsConflict()
    {
        //Arrange
        var (_, request) = await BuyTicketAsync("early-buyer@test.com");
        HttpClient worker = await _factory.CreateWorkerClientAsync("worker2@test.com");

        //Act
        HttpResponseMessage response = await worker.PostAsJsonAsync("/api/tickets/check-in", request);

        //Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CheckIn_AsVisitor_ReturnsForbidden()
    {
        //Arrange
        HttpClient visitor = await _factory.CreateVisitorClientAsync("not-a-worker@test.com");
        var request = new TicketCheckInRequest(new string('A', 32));

        //Act
        HttpResponseMessage response = await visitor.PostAsJsonAsync("/api/tickets/check-in", request);

        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<(int ScreeningId, TicketCheckInRequest Request)> BuyTicketAsync(string email)
    {
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient buyer = await _factory.CreateVisitorClientAsync(email);
        var hold = await PostAsync<HoldResponse>(buyer, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0]]));
        var booking = await PostAsync<BookingResponse>(buyer, "/api/bookings", new BookingAddRequest(hold.Id));

        return (screeningId, new TicketCheckInRequest(booking.Tickets[0].QrToken));
    }

    // The API doesn't allow screenings that start in less than an hour, so the start is moved directly in the database
    private async Task MoveScreeningCloserAsync(int screeningId)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        DateTime startsAtUtc = DateTime.UtcNow.AddMinutes(30);

        await context.Screenings
            .Where(s => s.Id == screeningId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.StartsAtUtc, startsAtUtc));
    }
}
