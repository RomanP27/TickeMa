using System.ComponentModel;
using TickeMa.Core.Contracts;
using TickeMa.Core.Schema;

namespace TickeMa.Core.Booking
{
    public class Seat : BookableElement, IDeletable, IRestorable<Seat>
    {
        public ChildDot Child { get; private set; }
        public SeatCategory Category { get; private set 
            { 
                if (value is SeatCategory.None) throw new InvalidEnumArgumentException("Category cannot be None.");
                field = value;
            } 
        }
        private Seat() : base() { }
        public Seat(SeatCreateCommand cmd) : base(cmd)
        { 
            Child = new ChildDot(new ChildDotCreateCommand(cmd.Cords, Id, HallId, Schema.ElementType.ChildDot));
        }
        public void MarkAsDeleted()
        {
            Child.MarkAsDeleted(this);
            IsDeleted = true;
        }
        public Seat Restore()
        {
            Child.Restore(this);
            IsDeleted = false;
            return this;
        }
    }
}