using Microsoft.AspNetCore.Components;
using TodoApp.Client.Web.Services;
using TodoApp.Shared.Controllers.Flight;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Client.Web.Components.Pages.Flights.Components;

public partial class EditorAddFlightModal
{
    [Parameter] public bool IsOpen { get; set; }
    [Parameter] public EventCallback<bool> IsOpenChanged { get; set; }

    [Parameter] public FlightDto Model { get; set; } = new();
    [Parameter] public EventCallback<FlightDto>? OnSubmit { get; set; }

    [Inject] public FlightLocalStorageService FlightStorage { get; set; } = default!;
    [AutoInject] private IFlightController flightController { get; set; } = default!;


    private string ModalTitle => Model.Id == string.Empty
        ? Localizer[nameof(AppStrings.Add)]
        : Localizer[nameof(AppStrings.Edit)];

    /// <summary>
    /// Save the flight using local storage, notify subscribers, then close modal
    /// </summary>
    private async Task Save()
    {
        if (Model.Id == string.Empty)
        {
            Model.Id = Guid.NewGuid().ToString();
            await flightController.Create(Model, CurrentCancellationToken);
        }
        else
        {
            await flightController.Update(Model, CurrentCancellationToken);
        }
        await Close();
        PubSubService.Publish(ClientAppMessages.FLIGHTS_UPDATED);
    }

    private async Task Close()
    {
        IsOpen = false;
        await IsOpenChanged.InvokeAsync(IsOpen);
    }
}
