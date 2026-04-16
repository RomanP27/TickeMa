using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Booking
{
    public abstract record BookableElementCreateCommand(Guid HallId, string Row, string Number, ElementType Type);
    public record SofaCreateCommand(Guid HallId, string Row, string Number, IReadOnlyCollection<Coordinates> Cords)
        : BookableElementCreateCommand(HallId, Row, Number, ElementType.Sofa);
    public record SeatCreateCommand(Guid HallId, string Row, string Number, Coordinates Cords) 
        : BookableElementCreateCommand(HallId, Row, Number, ElementType.Seat);
}
