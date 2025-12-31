using Riok.Mapperly.Abstractions;
using TodoApp.Server.Api.Models.Flight;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Server.Api.Mappers;

[Mapper]
public static partial class FlightMapper
{
    public static partial IQueryable<FlightDto> Project(this IQueryable<Flight> query);
    public static partial FlightDto Map(this Flight source);
    public static partial Flight Map(this FlightDto source);
    public static partial void Patch(this FlightDto source, Flight destination);
}
