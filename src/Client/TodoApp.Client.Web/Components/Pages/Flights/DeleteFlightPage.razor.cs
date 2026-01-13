using Microsoft.AspNetCore.Components;
using TodoApp.Client.Web.Services;
using TodoApp.Shared;
using TodoApp.Shared.Controllers.Flight;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Client.Web.Components.Pages.Flights;

public partial class DeleteFlightPage
{
    [Parameter] public string Id { get; set; }

    [AutoInject] private FlightLocalStorageService FlightStorage { get; set; } = default!;
    [AutoInject] private IFlightController flightController { get; set; } = default!;
    [AutoInject] private NavigationManager Navigation { get; set; } = default!;

    private FlightDto Model = new();

    protected override async Task OnInitAsync()
    {
        await base.OnInitAsync();

        var flights = await FlightStorage.GetAllAsync();

        Model = flights.FirstOrDefault(f => f.Id == Id)
            ?? throw new InvalidOperationException("Flight Not Found!");
    }

    private async Task Delete()
    {
        await FlightStorage.DeleteAsync(Model.Id);
        await flightController.Delete(Model.Id, CurrentCancellationToken);
        PubSubService.Publish(ClientAppMessages.FLIGHTS_UPDATED);
        Navigation.NavigateTo(PageUrls.Flights);
    }

    private void Close()
    {
        Navigation.NavigateTo(PageUrls.Flights);
    }
}
