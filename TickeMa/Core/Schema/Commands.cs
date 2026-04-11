using TickeMa.Core.Booking;
using TickeMa.Core.Domain;
using TickeMa.Core.Enums;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Schema
{
    public abstract record HallElementCreateCommand(Hall Hall, Coordinates Coordinates, HallElementType Type);
    public record SofaSliceCreateCommand(Hall Hall, Coordinates Coordinates, Sofa Sofa)
        : HallElementCreateCommand(Hall, Coordinates, HallElementType.SofaSlice);
}
