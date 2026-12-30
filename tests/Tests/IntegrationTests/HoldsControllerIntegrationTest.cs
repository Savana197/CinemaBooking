using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Tests.IntegrationTests;

public class HoldsControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public HoldsControllerIntegrationTest(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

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

    private static async Task<string> GetSeatStatusAsync(HttpClient client, int screeningId, int seatId)
    {
        var map = await client.GetFromJsonAsync<ScreeningSeatsResponse>($"/api/screenings/{screeningId}/seats")
            ?? throw new InvalidOperationException("Seat map is empty");
        return map.ScreeningSeats.Single(s => s.SeatId == seatId).Status;
    }
    private async Task<(int ScreeningId, List<int> SeatIds)> CreateScreeningAsync()
    {
        HttpClient admin = await _factory.CreateAdminClientAsync();
        // Tests in this class share one database, so names have to be unique
        string suffix = Guid.NewGuid().ToString("N")[..8];

        var cinema = await PostAsync<CinemaResponse>(admin, "/api/cinemas",
            new CinemaAddRequest($"Cinema {suffix}", "Beograd", $"Adresa {suffix}"));

        var hall = await PostAsync<HallResponse>(admin, "/api/halls",
            new HallAddRequest(cinema.Id, "Sala 1", 1, 12, [["STANDARD", "STANDARD", "STANDARD"]]));

        var movie = await PostAsync<MovieResponse>(admin, "/api/movies",
            new MovieAddRequest($"Movie {suffix}", null, 120, null, null, null));

        var screening = await PostAsync<ScreeningResponse>(admin, "/api/screenings",
            new ScreeningAddRequest(movie.Id, hall.Id, DateTime.UtcNow.AddDays(1), 500m));

        return (screening.Id, hall.Seats.Select(s => s.Id).ToList());
    }

    private static async Task<T> PostAsync<T>(HttpClient client, string url, object request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(url, request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException($"Empty response from {url}");
    }

}
