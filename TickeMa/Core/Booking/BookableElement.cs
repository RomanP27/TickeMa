using System.ComponentModel;
using TickeMa.Core.Domain;

namespace TickeMa.Core.Booking
{
    public abstract class BookableElement
    {
        public uint Xmin { get; }
        public Guid Id { get; private set; }
        public Hall Hall { get; private set; }
        public Guid HallId { get; private set; }
        public ElementType Type { get; private set 
            {
                if (value is Booking.ElementType.None) throw new InvalidEnumArgumentException("The value can't be null!");
                field = value;
            } 
        }
        public string Row
        {
            get; protected set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                field = value.Trim().ToLowerInvariant();
            }
        } = string.Empty;
        public string Number
        {
            get; protected set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                field = value.Trim().ToLowerInvariant();
            }
        } = string.Empty;
        protected BookableElement() { }
        protected static T Create<T>(Func<T> func, BookableElementCreateCommand command) where T : BookableElement
        {
            var result = func();
            result.Id = Guid.CreateVersion7();
            result.Type = command.Type;
            result.Hall = command.Hall;
            result.HallId = command.Hall.Id;
            result.Row = command.Row;
            result.Number = command.Number;
            return result;
        }
    }
}