using TickeMa.Core.Booking;
using TickeMa.Core.Contracts;

namespace TickeMa.Core.Schema
{
    public class ChildPoint : SchemaElement, IDeletable<BookableElement>, IRestorable<ChildPoint, BookableElement>
    {
        public BookableElement Parent { get; private set; }
        public Guid ParentId { get; private set; }
        public bool IsDeleted { get; private set; }

        public void MarkAsDeleted(BookableElement context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.Id != ParentId)
                throw new InvalidOperationException($"This childpoint with {Id} does not belong to the provided parent with Id {context.Id}. Expected Id: {ParentId}!"); //In future Ill create custom exception.
            IsDeleted = true;
        }

        public ChildPoint Restore(BookableElement context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.Id != ParentId)
                throw new InvalidOperationException($"This childpoint with {Id} does not belong to the provided parent with Id {context.Id}. Expected Id: {ParentId}!"); //In future Ill create custom exception.
            IsDeleted = false;
            return this;
        }
        public static ChildPoint Create(ChildPointCreateCommand cmd)
        => Create(() => new ChildPoint
            {
                Parent = cmd.BookableElement,
                ParentId = cmd.BookableElement.Id
            }, cmd);
        private ChildPoint() { }
    }
}