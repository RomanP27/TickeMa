using System.ComponentModel;
using TickeMa.Core.Contracts;
using TickeMa.Core.Domain;

namespace TickeMa.Core.Booking
{
    public abstract class BookableElement : IHaveDeleteStatus
    {
        public uint Xmin { get; }
        public Guid Id { get; private set; } //How I remember, EF core creates setters bypass my own. But I can make a mistake.
        public Hall Hall { get; private set; }
        public Guid HallId { get; private set; }
        public PhysicalState State { get; private set; }
        public bool IsDeleted { get; protected set; }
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
        protected static T Create<T>(T obj, BookableElementCreateCommand command) where T : BookableElement
        {
            obj.Id = Guid.CreateVersion7();
            obj.Type = command.Type;
            obj.Hall = command.Hall;
            obj.HallId = command.Hall.Id;
            obj.Row = command.Row;
            obj.Number = command.Number;
            obj.State = PhysicalState.Available;
            return obj;
        }
    }
}