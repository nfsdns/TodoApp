using Microsoft.AspNetCore.Components;
using TodoApp.Client.Web.Services;
using TodoApp.Shared;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Client.Web.Components.Pages.Flights;

public partial class EditFlightPage
{
    [Parameter] public string? Id { get; set; }

    [Inject] public FlightLocalStorageService FlightStorage { get; set; } = default!;
    [Inject] public NavigationManager Navigation { get; set; } = default!;

    private FlightDto Model = new();

    private bool IsEdit => !Id.IsWhiteSpace();

    private string PageTitle =>
        IsEdit
            ? Localizer[nameof(AppStrings.Edit)]
            : Localizer[nameof(AppStrings.Add)];

    protected override async Task OnInitAsync()
    {
        await base.OnInitAsync();

        if (IsEdit)
        {
            // Load flight by ID
            var flight = await FlightStorage.GetByIdAsync(Id!);

            if (flight is null)
            {
                // Flight not found, navigate back to list
                Navigation.NavigateTo(PageUrls.Flights);
                return;
            }

            Model = flight;
        }
        else
        {
            // Create new flight
            Model = new FlightDto
            {
                Id = Guid.NewGuid().ToString(),
                DepartureTime = DateTimeOffset.Now,
                ArrivalTime = DateTimeOffset.Now.AddHours(2)
            };
        }
    }

    private async Task SaveAsync()
    {
        // Save or update the flight
        await FlightStorage.SaveAsync(Model);

        // Publish event so flights list refreshes
        PubSubService.Publish(ClientAppMessages.FLIGHTS_UPDATED);

        // Navigate back to flights page
        Navigation.NavigateTo(PageUrls.Flights);
    }

    private void Cancel()
    {
        Navigation.NavigateTo(PageUrls.Flights);
    }
}
