using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Tests.IntegrationTests;

public class BookingsControllerIntegrationTest : IntegrationTestBase
{
    public BookingsControllerIntegrationTest(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task PostBooking_ActiveHold_SellsSeatsAndReturnsTickets()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient client = await _factory.CreateVisitorClientAsync("buyer@test.com");
        var hold = await PostAsync<HoldResponse>(client, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0], seatIds[1]]));

        //Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/bookings", new BookingAddRequest(hold.Id));

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var booking = await response.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(booking);
        Assert.Equal(2, booking.Tickets.Count);
        Assert.Equal(2, booking.Tickets.Select(t => t.QrToken).Distinct().Count());
        Assert.Equal(hold.TotalPrice, booking.TotalPrice);
        Assert.Equal(booking.TotalPrice, booking.Tickets.Sum(t => t.Price));

        Assert.Equal("Sold", await GetSeatStatusAsync(client, screeningId, seatIds[0]));
        Assert.Equal("Sold", await GetSeatStatusAsync(client, screeningId, seatIds[1]));
    }

    [Fact]
    public async Task PostBooking_SameHoldTwiceAtOnce_OnlyOneSucceeds()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient client = await _factory.CreateVisitorClientAsync("double-click@test.com");
        var hold = await PostAsync<HoldResponse>(client, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0]]));
        var request = new BookingAddRequest(hold.Id);

        //Act
        HttpResponseMessage[] responses = await Task.WhenAll(
            client.PostAsJsonAsync("/api/bookings", request),
            client.PostAsJsonAsync("/api/bookings", request));

        //Assert
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task PostBooking_AnotherUsersHold_ReturnsNotFound()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient owner = await _factory.CreateVisitorClientAsync("booking-owner@test.com");
        HttpClient other = await _factory.CreateVisitorClientAsync("booking-other@test.com");
        var hold = await PostAsync<HoldResponse>(owner, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0]]));

        //Act
        HttpResponseMessage response = await other.PostAsJsonAsync("/api/bookings", new BookingAddRequest(hold.Id));

        //Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Held", await GetSeatStatusAsync(owner, screeningId, seatIds[0]));
    }
}
