using TickeMa.Core.Booking.Commands;
using TickeMa.Core.Domain;

namespace TickeMa.Core.Booking
{
    public abstract class BookableElement
    {
        public uint Xmin { get; }
        public Guid Id { get; private set; }
        public Hall Hall { get; private set; }
        public Guid HallId { get; private set; }
        public string Row
        {
            get; protected set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Row cannot be null or whitespace.", nameof(value));
                field = value;
            }
        } = string.Empty;
        public string Number
        {
            get; protected set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Number cannot be null or whitespace.", nameof(value));
                field = value;
            }
        } = string.Empty;
        protected BookableElement() { }
        protected static T Create<T>(Func<T> func, BookableElementCreateCommand command) where T : BookableElement
        {
            var result = func();
            result.Id = Guid.CreateVersion7();
            result.Hall = command.Hall;
            result.HallId = command.Hall.Id;
            result.Row = command.Row;
            result.Number = command.Number;
            return result;
        }
    }
}