using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Shared.Controllers.Flight;

[Route("api/[controller]/[action]/"), AuthorizedApi]
public interface IFlightController : IAppController
{
    [HttpGet("{id}")]
    Task<FlightDto> Get(string id, CancellationToken cancellationToken);

    [HttpPost]
    Task<FlightDto> Create(FlightDto dto, CancellationToken cancellationToken);

    [HttpPut]
    Task<FlightDto> Update(FlightDto dto, CancellationToken cancellationToken);

    [HttpDelete("{id}")]
    Task Delete(string id, CancellationToken cancellationToken);

    [HttpGet]
    Task<List<FlightDto>> Get(CancellationToken cancellationToken) => default!;
}
