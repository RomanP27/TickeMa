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
        public void MarkAsDeleted()
        {
            if (IsUsing) throw new InvalidOperationException("Can't delete using object!");
            Child.MarkAsDeleted(this);
            IsDeleted = true;
        }
        public Seat Restore()
        {
            Child.Restore(this);
            IsDeleted = false;
            return this;
        }
        public static Seat Create(SeatCreateCommand cmd) 
        {
            var seat = Create(new Seat(), cmd);
            seat.Child = ChildDot.Create(new ChildPointCreateCommand(cmd.Cords, seat, Schema.ElementType.ChildDot));
            return seat;
        }
    }
}