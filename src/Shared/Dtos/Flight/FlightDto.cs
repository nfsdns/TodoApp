using System;

namespace TodoApp.Shared.Dtos.Flight;

[DtoResourceType(typeof(AppStrings))]
public class FlightDto : BaseDtoTableData
{
    [Required(ErrorMessage = nameof(AppStrings.RequiredAttribute_ValidationError))]
    [Display(Name = nameof(AppStrings.Title))]
    public string FlightNumber { get; set; } = default!;
    public Guid FlightId { get; set; }
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTimeOffset? DepartureTime { get; set; }
    public DateTimeOffset? ArrivalTime { get; set; }
}
