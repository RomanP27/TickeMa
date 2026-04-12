using TickeMa.Core.Booking;
using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Schema
{
    public abstract record SchemaPointCreateCommand(Hall Hall, Coordinates Coordinates, Schema.ElementType Type);
    public record ChildPointCreateCommand(Hall Hall, Coordinates Coordinates, BookableElement BookableElement, Schema.ElementType Type)
        : SchemaPointCreateCommand(Hall, Coordinates, Type);
}
