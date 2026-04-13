using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Booking
{
    public abstract record BookableElementCreateCommand(Hall Hall, string Row, string Number, ElementType Type);
    public record SofaCreateCommand(Hall Hall, string Row, string Number, IReadOnlyCollection<Coordinates> Cords)
        : BookableElementCreateCommand(Hall, Row, Number, ElementType.Sofa);
    public record SeatCreateCommand(Hall Hall, string Row, string Number, Coordinates Cords) 
        : BookableElementCreateCommand(Hall, Row, Number, ElementType.Seat);
}
