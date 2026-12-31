using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.RepositoryContracts;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaBooking.Tests.IntegrationTests;

public class HoldsControllerIntegrationTest : IntegrationTestBase
{
    public HoldsControllerIntegrationTest(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task PostHold_FiftyUsersSameSeat_OnlyOneSucceeds()
    {
        //Arrange
        const int userCount = 50;
        var (screeningId, seatIds) = await CreateScreeningAsync();
        var request = new HoldAddRequest(screeningId, [seatIds[0]]);

        List<HttpClient> clients = [];
        for (int i = 0; i < userCount; i++)
        {
            clients.Add(await _factory.CreateVisitorClientAsync($"visitor{i}@test.com"));
        }

        //Act
        HttpResponseMessage[] responses = await Task.WhenAll(
            clients.Select(client => client.PostAsJsonAsync("/api/holds", request)));

        //Assert
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(userCount - 1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));

        var map = await clients[0].GetFromJsonAsync<ScreeningSeatsResponse>($"/api/screenings/{screeningId}/seats");
        Assert.NotNull(map);
        Assert.Equal("Held", map.ScreeningSeats.Single(s => s.SeatId == seatIds[0]).Status);
    }

    [Fact]
    public async Task PostHold_SameUserDifferentSeats_OnlyOneSucceeds()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient client = await _factory.CreateVisitorClientAsync("two-tabs@test.com");

        //Act
        HttpResponseMessage[] responses = await Task.WhenAll(
            client.PostAsJsonAsync("/api/holds", new HoldAddRequest(screeningId, [seatIds[0]])),
            client.PostAsJsonAsync("/api/holds", new HoldAddRequest(screeningId, [seatIds[1]])));

        //Assert
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }
    [Fact]
    public async Task DeleteHold_OwnHold_ReleasesSeat()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient client = await _factory.CreateVisitorClientAsync("own-hold@test.com");
        var hold = await PostAsync<HoldResponse>(client, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0]]));

        //Act
        HttpResponseMessage response = await client.DeleteAsync($"/api/holds/{hold.Id}");

        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Available", await GetSeatStatusAsync(client, screeningId, seatIds[0]));
    }

    [Fact]
    public async Task DeleteHold_AnotherUsersHold_ReturnsNotFound()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient owner = await _factory.CreateVisitorClientAsync("hold-owner@test.com");
        HttpClient other = await _factory.CreateVisitorClientAsync("other-user@test.com");
        var hold = await PostAsync<HoldResponse>(owner, "/api/holds", new HoldAddRequest(screeningId, [seatIds[0]]));

        //Act
        HttpResponseMessage response = await other.DeleteAsync($"/api/holds/{hold.Id}");

        //Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Held", await GetSeatStatusAsync(owner, screeningId, seatIds[0]));
    }

    [Fact]
    public async Task DeleteHold_NonExistingHold_ReturnsNotFound()
    {
        //Arrange
        HttpClient client = await _factory.CreateVisitorClientAsync("no-hold@test.com");

        //Act
        HttpResponseMessage response = await client.DeleteAsync($"/api/holds/{Guid.NewGuid()}");

        //Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ExpireHolds_ExpiredHold_ReleasesSeat()
    {
        //Arrange
        var (screeningId, seatIds) = await CreateScreeningAsync();
        HttpClient client = await _factory.CreateVisitorClientAsync("expired-hold@test.com");
        var request = new HoldAddRequest(screeningId, [seatIds[0]]);
        await PostAsync<HoldResponse>(client, "/api/holds", request);

        //Act
        using (var scope = _factory.Services.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<ISeatHoldRepository>();
            // Holds last 10 minutes, so 11 minutes from now this one is expired
            await repository.ExpireHolds(DateTime.UtcNow.AddMinutes(11), CancellationToken.None);
        }

        //Assert
        Assert.Equal("Available", await GetSeatStatusAsync(client, screeningId, seatIds[0]));

        HttpResponseMessage secondHold = await client.PostAsJsonAsync("/api/holds", request);
        Assert.Equal(HttpStatusCode.OK, secondHold.StatusCode);
    }
}
