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
        public void SetHall(Hall hall)
        {
            Hall = hall;
            HallId = hall.Id;
        }
        public void SetCoordinates(Coordinates coordinates) => Coordinates = coordinates;
        public static T Create<T>(Func<T> func) where T : HallElement
        {
            var result = func();
            result.Id = Guid.CreateVersion7();
            return result;
        }
        protected HallElement() { }
        
    }
}