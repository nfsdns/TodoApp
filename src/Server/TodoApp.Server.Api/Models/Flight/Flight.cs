using CommunityToolkit.Datasync.Server.EntityFrameworkCore;
using TodoApp.Server.Api.Models.Identity;

namespace TodoApp.Server.Api.Models.Flight;

public class Flight : BaseEntityTableData
{
    [ForeignKey(nameof(FlightId))]
    public Guid FlightId { get; set; }
    [Required]
    public string FlightNumber { get; set; } = default!;
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTimeOffset? DepartureTime { get; set; }
    public DateTimeOffset? ArrivalTime { get; set; }
}
