using Microsoft.AspNetCore.Components;
using TodoApp.Client.Web.Services;
using TodoApp.Shared.Controllers.Flight;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Client.Web.Components.Pages.Flights;

public partial class FlightPage
{

    private bool isEditModalOpen;
    private bool isDeleteModalOpen;
    private List<FlightDto> flights = [];
    private FlightDto selectedFlight = new();

    private Action? unsubscribe;


    [Inject] public FlightLocalStorageService FlightStorage { get; set; } = default!;
    [Inject] public IFlightController flightController { get; set; } = default!;


    protected override async Task OnInitAsync()
    {
        await base.OnInitAsync();

        await LoadFlightsAsync();

        unsubscribe = PubSubService.Subscribe(ClientAppMessages.FLIGHTS_UPDATED, async _ =>
        {
            await LoadFlightsAsync();
            StateHasChanged();
        });
    }

    private async Task LoadFlightsAsync()
    {
        flights = await FlightStorage.GetAllAsync();
        if (flights.Count == 0)
        {
            flights = await flightController.Get(CurrentCancellationToken);
        }
    }

    private void OpenEditModal(FlightDto flight)
    {
        // create a copy to avoid editing list before save
        selectedFlight = new FlightDto
        {
            Id = flight.Id,
            FlightNumber = flight.FlightNumber,
            Origin = flight.Origin,
            Destination = flight.Destination,
            DepartureTime = flight.DepartureTime,
            ArrivalTime = flight.ArrivalTime
        };

        isEditModalOpen = true;
    }

    private void OpenCreateModal()
    {
        isEditModalOpen = true;
    }

    private void OpenDeleteModal(FlightDto flight)
    {
        selectedFlight = flight;
        isDeleteModalOpen = true;
    }


    protected override ValueTask DisposeAsync(bool disposing)
    {
        if (disposing)
        {
            unsubscribe?.Invoke();
        }

        return base.DisposeAsync(disposing);
    }
}
