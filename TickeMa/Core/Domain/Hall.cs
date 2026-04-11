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
        private readonly List<HallElement> _schema = [];
        private readonly List<BookableElement> _bookableElements = [];
        public IReadOnlyCollection<HallElement> Schema => _schema;
        public IReadOnlyCollection<BookableElement> BookableElements => _bookableElements;
        public Hall(string name)
        {
            Name = name;
        }

        private Hall() { }
        public void SyncElements(IEnumerable<HallElement> elements)
        {
            var currentSchema = _schema.ToDictionary(e => e.Coordinates);
            foreach (var element in elements)
            {
                if (currentSchema.TryAdd(element.Coordinates, element)) // Пробуем добавыить элемент. Если получилось, значит место не занято.
                {
                    _schema.Add(element);
                    element.SetHall(this);
                    continue;
                }
                var currentElement = currentSchema[element.Coordinates];
                if (currentElement.Id != element.Id) // Если элемент с такими координатами уже есть, и это не он же, то это конфликт.
                    throw new InvalidOperationException($"Coordinates {element.Coordinates} are already occupied by another element.");


            }
        }
        public bool TryRename(string newName)
        {
            if (Name == newName) return false;
            Name = newName;
            return true;
        }
        public void MarkAsDeleted()
        {
            IsDeleted = true;
        }
        public void SetDeleteStatus()
        {
            foreach (var element in Schema)
            {
                element.SetDeleteStatus();
            }
            IsDeleted = true;
        }
    }
}