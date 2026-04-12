using TickeMa.Core.Contracts;
using TickeMa.Core.Enums;
using TickeMa.Core.Schema;

namespace TickeMa.Core.Booking
{
    public class BookableSeat : BookableElement, IDeletable, IRestorable<BookableSeat>
    {
        public bool IsDeleted { get; private set; }
        public Guid SeatId { get; private set; }
        public SeatState State { get; private set; }
        public SeatCategory Category { get; private set 
            { 
                if (value == SeatCategory.None) throw new ArgumentException("Category cannot be None.", nameof(value));
                field = value;
            } 
        }
        private BookableSeat() : base() { }

        public void MarkAsDeleted()
        {
            
        }
        public BookableSeat Restore()
        {
            return this;
        }
    }
}