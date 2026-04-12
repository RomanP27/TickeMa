using TickeMa.Core.Booking;
using TickeMa.Core.Enums;
using TickeMa.Core.Schema;

namespace TickeMa.Core.Domain
{
    public class Hall
    {
        public Guid Id { get; private set; }
        public uint Xmin { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public HallStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }
        private readonly List<SchemaElement> _schema = [];
        private readonly List<BookableElement> _bookableElements = [];
        public IReadOnlyCollection<SchemaElement> Schema => _schema;
        public IReadOnlyCollection<BookableElement> BookableElements => _bookableElements;
        public Hall(string name)
        {
            Name = name;
        }

        private Hall() { }
        public bool TryRename(string newName)
        {
            if (Name == newName) return false;
            Name = newName;
            return true;
        }
    }
}