using System.ComponentModel;
using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Schema
{
    public abstract class SchemaElement
    {
        public uint Xmin { get; private set; }
        public Guid HallId { get; private set; }
        public Schema.ElementType Type { get; private set 
            { 
                if (value == Schema.ElementType.None) throw new InvalidEnumArgumentException("Elemnt type can't be None!");
                field = value;
            }
        }
        public Guid Id { get; private set; }
        public Coordinates Coordinates { get; private set; }
        protected SchemaElement() { }
        protected SchemaElement(SchemaDotCreateCommand cmd) 
        {
            Id = Guid.CreateVersion7();
            HallId = cmd.OwnerId;
            Coordinates = cmd.Coordinates;
            Type = cmd.Type;
        }
        
    }
}