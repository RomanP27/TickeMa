using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Schema
{
    public abstract record SchemaDotCreateCommand(Guid OwnerId, Coordinates Coordinates, Schema.ElementType Type);
    public record ChildDotCreateCommand(Coordinates Coordinates, Guid ParentId, Guid OwnerId, Schema.ElementType Type)
        : SchemaDotCreateCommand(OwnerId, Coordinates, Type);
}
