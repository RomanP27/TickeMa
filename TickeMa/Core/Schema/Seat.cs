using TickeMa.Core.Booking;
using TickeMa.Core.Contracts;

namespace TickeMa.Core.Schema
{
    public class Seat : HallElement, IHaveDeleteStatus
    {
        public BookableSeat BookableSeat { get; private set; }
        public Guid BookableSeatId { get; private set; }
        public bool IsDeleted { get; private set; }
        private Seat() : base() { }
        public void MarkAsDeleted(BookableSeat bookableSeat)
        {
            ArgumentNullException.ThrowIfNull(bookableSeat);
            if (BookableSeatId != bookableSeat.Id)
                throw new InvalidOperationException("This seat does not belong to providered bookable seat");
            IsDeleted = true;
        }
        public Seat Restore(BookableSeat bookableSeat)
        {
            ArgumentNullException.ThrowIfNull(bookableSeat);
            if (BookableSeatId != bookableSeat.Id)
                throw new InvalidOperationException("This seat does not belong to providered bookable seat");
            IsDeleted = false;
            return this;
        }

    }
}