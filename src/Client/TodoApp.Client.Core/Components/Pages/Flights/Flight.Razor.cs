//using TodoApp.Shared.Controllers.Flight;
//using TodoApp.Shared.Dtos.Flight;

//namespace TodoApp.Client.Core.Components.Pages;

//public partial class Flights
//{
//    [Inject] private IFlightController FlightController { get; set; } = default!;
//    [Inject] private NavigationManager Navigation { get; set; } = default!;

//    private BitDataGrid<FlightDto>? gridRef;
//    private bool isLoading = true;

//    protected override async Task OnInitAsync()
//    {
//        await base.();

//        selectedFilter = nameof(AppStrings.All);
//        selectedSort = nameof(AppStrings.Alphabetical);

//        await LoadFlights();
//    }
//    private async ValueTask<BitGridItem<FlightDto>> LoadFlights(
//        BitGridItem<FlightDto> request)
//    {
//        try
//        {
//            // Convert grid request to OData query
//            var odataQuery = request.ToODataQuery<FlightDto>();

//            var result = await FlightController.GetFlights(odataQuery, request.CancellationToken);

//            return new Bitgrid<FlightDto>
//            {
//                Items = result.Items,
//                TotalCount = result.TotalCount
//            };
//        }
//        catch
//        {
//            return new BitGridItemsProviderResult<FlightDto>
//            {
//                Items = Array.Empty<FlightDto>(),
//                TotalCount = 0
//            };
//        }
//    }

//    private void CreateNew()
//        => Navigation.NavigateTo("/flights/new");

//    private void Edit(FlightDto flight)
//        => Navigation.NavigateTo($"/flights/edit/{flight.Id}");

//    private FlightDto? deletingFlight;
//    private bool isDeleteDialogOpen;

//    private async Task Delete(FlightDto flight)
//    {
//        deletingFlight = flight;
//        isDeleteDialogOpen = true;
//    }

//    private async Task ConfirmDelete()
//    {
//        if (deletingFlight is null) return;

//        await FlightController.Delete(deletingFlight.Id, CancellationToken.None);

//        if (gridRef is not null)
//            await gridRef.ReloadAsync();

//        deletingFlight = null;
//        isDeleteDialogOpen = false;
//    }

//    private void CancelDelete()
//    {
//        deletingFlight = null;
//        isDeleteDialogOpen = false;
//    }
//}
