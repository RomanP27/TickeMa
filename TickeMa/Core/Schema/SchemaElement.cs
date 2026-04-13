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
        public Hall Hall { get; private set; }
        public Guid Id { get; private set; }
        public Coordinates Coordinates { get; private set; }
        protected static T Create<T>(T obj, SchemaPointCreateCommand command) where T : SchemaElement
        {
            obj.Id = Guid.CreateVersion7();
            obj.Hall = command.Hall;
            obj.HallId = command.Hall.Id;
            obj.Coordinates = command.Coordinates;
            obj.Type = command.Type;
            return obj;
        }
        protected SchemaElement() { }
        
    }
}