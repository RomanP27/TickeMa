using TickeMa.Core.Booking;
using TickeMa.Core.Contracts;
using TickeMa.Core.Domain;
using TickeMa.Core.Enums;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Schema
{
    public abstract class HallElement
    {
        public uint Xmin { get; private set; }
        public Guid HallId { get; private set; }
        public HallElementType Type { get; private set; }
        public Hall Hall { get; private set; }
        public Guid Id { get; private set; }
        public Coordinates Coordinates { get; private set; }
        public static T Create<T>(Func<T> func, HallElementCreateCommand command) where T : HallElement
        {
            var result = func();
            result.Id = Guid.CreateVersion7();
            result.Hall = command.Hall;
            result.HallId = command.Hall.Id;
            result.Coordinates = command.Coordinates;
            result.Type = command.Type;
            return result;
        }
        protected HallElement() { }
        
    }
}