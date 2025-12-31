using TodoApp.Shared.Controllers.Flight;
using TodoApp.Shared.Dtos.Flight;

namespace TodoApp.Server.Api.Controllers.Flight;

[ApiController, Route("api/[controller]/[action]")]
[Authorize(Policy = AuthPolicies.PRIVILEGED_ACCESS)]
[Authorize(Policy = AppFeatures.Flight.ManageFlight)]
public partial class FlightController : AppControllerBase, IFlightController
{

    [HttpGet, EnableQuery]
    public IQueryable<FlightDto> Get()
    {
        return DbContext.Flights
            .AsNoTracking()
            .Project();
    }

    [HttpGet]
    public async Task<PagedResponse<FlightDto>> GetFlights(
        ODataQueryOptions<FlightDto> odataQuery,
        CancellationToken cancellationToken)
    {
        var query = (IQueryable<FlightDto>)odataQuery.ApplyTo(
            Get(),
            ignoreQueryOptions: AllowedQueryOptions.Top | AllowedQueryOptions.Skip);

        var totalCount = await query.LongCountAsync(cancellationToken);

        query = query
            .SkipIf(odataQuery.Skip is not null, odataQuery.Skip?.Value)
            .TakeIf(odataQuery.Top is not null, odataQuery.Top?.Value);

        return new PagedResponse<FlightDto>(
            await query.ToArrayAsync(cancellationToken),
            totalCount);
    }

    [HttpGet("{flightId:guid}")]
    public async Task<FlightDto> Get(Guid flightId, CancellationToken cancellationToken)
    {
        var dto = await Get()
            .FirstOrDefaultAsync(f => f.FlightId == flightId, cancellationToken)
            ?? throw new ResourceNotFoundException(
                Localizer[nameof(AppStrings.FlightCouldNotBeFound)]);

        return dto;
    }
    
    [HttpPost]
    public async Task<FlightDto> Create(
        FlightDto dto,
        CancellationToken cancellationToken)
    {
        var entityToAdd = dto.Map();

        entityToAdd.FlightId = Guid.NewGuid();
        entityToAdd.UpdatedAt = DateTimeOffset.UtcNow;

        await DbContext.Flights.AddAsync(entityToAdd, cancellationToken);
        await DbContext.SaveChangesAsync(cancellationToken);

        return entityToAdd.Map();
    }

    [HttpPut]
    public async Task<FlightDto> Update(
        FlightDto dto,
        CancellationToken cancellationToken)
    {
        var entityToUpdate = await DbContext.Flights
            .FirstOrDefaultAsync(f => f.FlightId == dto.FlightId, cancellationToken)
            ?? throw new ResourceNotFoundException(
                Localizer[nameof(AppStrings.FlightCouldNotBeFound)]);

        dto.Patch(entityToUpdate);
        entityToUpdate.UpdatedAt = DateTimeOffset.UtcNow;

        await DbContext.SaveChangesAsync(cancellationToken);

        return entityToUpdate.Map();
    }

    [HttpDelete("{flightId:guid}")]
    public async Task Delete(Guid flightId, CancellationToken cancellationToken)
    {
        DbContext.Flights.Remove(new() { FlightId = flightId });

        var affectedRows = await DbContext.SaveChangesAsync(cancellationToken);

        if (affectedRows < 1)
            throw new ResourceNotFoundException(
                Localizer[nameof(AppStrings.FlightCouldNotBeFound)]);
    }
}
