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
        protected static T Create<T>(Func<T> func, SchemaPointCreateCommand command) where T : SchemaElement
        {
            var result = func();
            result.Id = Guid.CreateVersion7();
            result.Hall = command.Hall;
            result.HallId = command.Hall.Id;
            result.Coordinates = command.Coordinates;
            result.Type = command.Type;
            return result;
        }
        protected SchemaElement() { }
        
    }
}