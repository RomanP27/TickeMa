using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Booking
{
    public abstract record BookableElementCreateCommand(Hall Hall, string Row, string Number);
    public record SofaCreateCommand(Hall Hall, string Row, string Number, IReadOnlyCollection<Coordinates> Slices)
        : BookableElementCreateCommand(Hall, Row, Number);
}
