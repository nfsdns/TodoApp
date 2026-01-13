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
        var json = await _js.InvokeAsync<string>("localStorage.getItem", StorageKey);
        if (json is null)
            return new List<FlightDto>();
        else
            return JsonSerializer.Deserialize<List<FlightDto>>(json) ?? new List<FlightDto>();
    }

    public async Task<FlightDto?> GetByIdAsync(string id)
    {
        var flights = await GetAllAsync();
        return flights.FirstOrDefault(f => f.Id == id);
    }

    public async Task SaveAllAsync(List<FlightDto> flights)
    {
        var json = JsonSerializer.Serialize(flights);
        await _js.InvokeAsync<object>("localStorage.setItem", StorageKey, json);
    }

    /// <summary>
    /// Save a single flight. Adds if new, updates if exists.
    /// </summary>
    public async Task SaveAsync(FlightDto flight)
    {
        var flights = await GetAllAsync();

        var existing = flights.FirstOrDefault(f => f.Id == flight.Id);
        if (existing is null)
        {
            flights.Add(flight);
        }
        else
        {
            existing.FlightNumber = flight.FlightNumber;
            existing.Origin = flight.Origin;
            existing.Destination = flight.Destination;
            existing.DepartureTime = flight.DepartureTime;
            existing.ArrivalTime = flight.ArrivalTime;
        }

        await SaveAllAsync(flights);
    }

    /// <summary>
    /// Delete a flight by its id.
    /// </summary>
    public async Task DeleteAsync(string id)
    {
        var flights = await GetAllAsync();
        flights.RemoveAll(f => f.Id == id);
        await SaveAllAsync(flights);
    }

    /// <summary>
    /// Optional: generate mock flights
    /// </summary>
    public async Task InitializeMockFlightsAsync()
    {
        var flights = await GetAllAsync();
        if (!flights.Any())
        {
            //flights = GenerateMockFlights();
            await SaveAllAsync(flights);
        }
    }

    private List<FlightDto> GenerateMockFlights()
    {
        var random = new Random();
        var origins = new[] { "New York", "London", "Paris", "Tokyo", "Berlin" };
        var destinations = new[] { "Dubai", "Rome", "Toronto", "Madrid", "Seoul" };

        return Enumerable.Range(1, 50).Select(i => new FlightDto
        {
            Id = Guid.NewGuid().ToString(),
            FlightNumber = $"FL{i:0000}",
            Origin = origins[random.Next(origins.Length)],
            Destination = destinations[random.Next(destinations.Length)],
            DepartureTime = DateTimeOffset.UtcNow.AddHours(random.Next(-48, 48)),
            ArrivalTime = DateTimeOffset.UtcNow.AddHours(random.Next(1, 72))
        }).ToList();
    }
}
