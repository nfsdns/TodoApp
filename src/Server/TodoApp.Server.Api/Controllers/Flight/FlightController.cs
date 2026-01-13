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

    [HttpGet("{id}")]
    public async Task<FlightDto> Get(string id, CancellationToken cancellationToken)
    {
        var dto = await Get()
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken)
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

        entityToAdd.Id = Guid.NewGuid().ToString();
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
            .FirstOrDefaultAsync(f => f.Id == dto.Id, cancellationToken)
            ?? throw new ResourceNotFoundException(
                Localizer[nameof(AppStrings.FlightCouldNotBeFound)]);

        dto.Patch(entityToUpdate);
        entityToUpdate.UpdatedAt = DateTimeOffset.UtcNow;

        await DbContext.SaveChangesAsync(cancellationToken);

        return entityToUpdate.Map();
    }

    [HttpDelete("{id}")]
    public async Task Delete(string id, CancellationToken cancellationToken)
    {
        DbContext.Flights.Remove(new() { Id = id });

        var affectedRows = await DbContext.SaveChangesAsync(cancellationToken);

        if (affectedRows < 1)
            throw new ResourceNotFoundException(
                Localizer[nameof(AppStrings.FlightCouldNotBeFound)]);
    }
}
