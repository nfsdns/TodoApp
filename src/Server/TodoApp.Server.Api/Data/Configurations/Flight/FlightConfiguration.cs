using TodoApp.Server.Api.Models.PushNotification;
using TodoApp.Server.Api.Models.Todo;

namespace TodoApp.Server.Api.Data.Configurations.Flight;

public class FlightConfiguration : IEntityTypeConfiguration<Models.Flight.Flight>
{
    public void Configure(EntityTypeBuilder<Models.Flight.Flight> builder)
    {
        builder
           .HasIndex(b => b.FlightNumber)
           .HasFilter($"[{nameof(Models.Flight.Flight.FlightNumber)}] IS NOT NULL")
           .IsUnique();
    }
}
