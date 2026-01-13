using Microsoft.AspNetCore.Components;
using TodoApp.Shared.Controllers.Flight;

namespace TodoApp.Client.Web.Components.Pages.Flights.Components;

public partial class DeleteFlightModal
{
    [Parameter] public bool IsOpen { get; set; }
    [Parameter] public EventCallback<bool> IsOpenChanged { get; set; }

    [Parameter] public string Id { get; set; }

    [AutoInject] private IFlightController flightController { get; set; } = default!;   

    private async Task DeleteFlight()
    {
        await flightController.Delete(Id, CurrentCancellationToken);
        await Close();

        PubSubService.Publish(ClientAppMessages.FLIGHTS_UPDATED);
    }

    private async Task Close()
    {
        IsOpen = false;
        await IsOpenChanged.InvokeAsync(IsOpen);
    }
}
