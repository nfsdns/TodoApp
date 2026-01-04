using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Client.Web.Services;

public class FlightLocalStorageService
{
    private const string StorageKey = "mock_flights";
    private readonly IJSRuntime _js;

    public FlightLocalStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<List<FlightDto>> GetAllAsync()
    {
        var json = await _js.InvokeAsync<string>(
            "localStorage.getItem", StorageKey);

        //if (string.IsNullOrWhiteSpace(json))
        //{
        //    var flights = GenerateMockFlights();
        //    await SaveAllAsync(flights);
        //    return flights;
        //}

        return JsonSerializer.Deserialize<List<FlightDto>>(json)
               ?? new List<FlightDto>();
    }

    public async Task SaveAllAsync(List<FlightDto> flights)
    {
        var json = JsonSerializer.Serialize(flights);
        await _js.InvokeAsync<object>(
            "localStorage.setItem", StorageKey, json);
    }

    private List<FlightDto> GenerateMockFlights()
    {
        var random = new Random();
        var origins = new[] { "New York", "London", "Paris", "Tokyo", "Berlin" };
        var destinations = new[] { "Dubai", "Rome", "Toronto", "Madrid", "Seoul" };

        return Enumerable.Range(1, 50).Select(i => new FlightDto
        {
            FlightId = Guid.NewGuid(),
            FlightNumber = $"FL{i:0000}",
            Origin = origins[random.Next(origins.Length)],
            Destination = destinations[random.Next(destinations.Length)],
            DepartureTime = DateTimeOffset.UtcNow.AddHours(random.Next(-48, 48)),
            ArrivalTime = DateTimeOffset.UtcNow.AddHours(random.Next(1, 72))
        }).ToList();
    }
}


