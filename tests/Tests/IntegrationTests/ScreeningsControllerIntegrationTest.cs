using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;

namespace CinemaBooking.Tests.IntegrationTests;

public class ScreeningsControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ScreeningsControllerIntegrationTest(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostScreening_SimultaneousOverlappingRequests_OnlyOneSucceeds()
    {
        //Arrange
        HttpClient client = await _factory.CreateAdminClientAsync();

        var cinemaRequest = new CinemaAddRequest("Cineplexx", "Beograd", "Bulevar Mihajla Pupina 4");
        var cinemaResponse = await client.PostAsJsonAsync("/api/cinemas", cinemaRequest);
        var cinema = await cinemaResponse.Content.ReadFromJsonAsync<CinemaResponse>() ?? throw new NotFoundException("Adding cinema failed");

        var hallRequest = new HallAddRequest(
            CinemaId: cinema.Id,
            Name: "Sala 1",
            GridRows: 2,
            GridColumns: 12,
            Rows:
            [
                ["STANDARD", "STANDARD", "STANDARD"],
                ["VIP", "VIP"]
            ]);
        var hallResponse = await client.PostAsJsonAsync("/api/halls", hallRequest);
        var hall = await hallResponse.Content.ReadFromJsonAsync<HallResponse>() ?? throw new NotFoundException("Adding hall failed");

        var movieRequest = new MovieAddRequest(
            Title: "Inception",
            Description: null,
            DurationMinutes: 148,
            AgeRating: null,
            ReleaseDate: null,
            PosterUrl: null);
        var movieResponse = await client.PostAsJsonAsync("/api/movies", movieRequest);
        var movie = await movieResponse.Content.ReadFromJsonAsync<MovieResponse>() ?? throw new NotFoundException("Adding movie failed");

        var screeningRequest = new ScreeningAddRequest(
            MovieId: movie.Id,
            HallId: hall.Id,
            StartsAtUtc: DateTime.UtcNow.AddDays(1),
            BasePrice: 500m);

        //Act
        Task<HttpResponseMessage> first = client.PostAsJsonAsync("/api/screenings", screeningRequest);
        Task<HttpResponseMessage> second = client.PostAsJsonAsync("/api/screenings", screeningRequest);
        HttpResponseMessage[] responses = await Task.WhenAll(first, second);

        //Assert
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }
}
