using System.ComponentModel;
using TickeMa.Core.Contracts;

namespace TickeMa.Core.Booking
{
    public abstract class BookableElement : IHaveDeleteStatus
    {
        public uint Xmin { get; }
        public Guid Id { get; private set; }
        public Guid HallId { get; private set; }
        public bool IsDeleted { get; protected set; }
        public bool IsAvailable { get; protected set; } 
        public ElementType Type
        {
            get; private set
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
                field = value.Trim();
            }
        } = string.Empty;
        public string Number
        {
            get; protected set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                field = value.Trim();
            }
        } = string.Empty;
        protected BookableElement() { }
        protected BookableElement(BookableElementCreateCommand cmd)
        {
            Id = Guid.CreateVersion7();
            Type = cmd.Type;
            Row = cmd.Row;
            Number = cmd.Number;
            HallId = cmd.HallId;
            IsAvailable = true;
        }
    }
}