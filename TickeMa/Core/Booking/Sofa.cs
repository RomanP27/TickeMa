using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.Collections.Immutable;
using TickeMa.Core.Contracts;
using TickeMa.Core.Domain;
using TickeMa.Core.Schema;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Booking
{
    /// <summary>
    /// Sofa is bookable element.
    /// Can be created, marked as deleted and restored.
    /// Rich domain model.
    /// </summary>
    public class Sofa : BookableElement, IDeletable, IRestorable<Sofa>
    {
        public List<SofaSlice> Slices { get; private set; } = [];
        public bool IsDeleted  { get; private set;  }
        private Sofa() { }

        //Works.
        /// <summary>
        /// Create the sofa.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Thrown when there are collisions or disconnected slices.</exception>
        public static Sofa CreateSofa(SofaCreateCommand command)
        {
            var currentSchema = command.Slices.Select(x => x.Coordinates).ToImmutableHashSet();
            if (currentSchema.Count < command.Slices.Count) throw new ArgumentException("Collisions are discovered!");
            var verifiedSchema = new HashSet<Coordinates>();
            var queue = new Queue<Coordinates>();
            var startNode = currentSchema.First();
            queue.Enqueue(startNode);
            verifiedSchema.Add(startNode);
            while (queue.Count > 0)
            {
                var cord = queue.Dequeue();
                foreach (var neighbour in GetNeighbours(currentSchema, cord))
                {
                    if (verifiedSchema.Add(neighbour))
                        queue.Enqueue(neighbour);
                }
            }
            if (verifiedSchema.Count != currentSchema.Count)
                throw new ArgumentException("Some slices are not connected between each other!");
            return Create(() => new Sofa
            {
                Slices = command.Slices.ToList(),
            }, command);
        }
        //Works.
        /// <summary>
        /// Mark object and slices as deleted.
        /// </summary>
        public void MarkAsDeleted()
        {
            foreach (var slice in Slices)
            {
                slice.SetDeleteStatus(this);
            }
            IsDeleted = true;
        }
        //Works.
        /// <summary>
        /// Restore the sofa and all slices.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Sofa Restore()
        {
            if (!IsDeleted) throw new InvalidOperationException("Sofa is not deleted!");
            foreach (var slice in Slices)
            {
                slice.Restore(this);
            }
            IsDeleted = false;
            return this;
        }
        public void SetRow(string row) => Row = row;
        public void SetNumber(string number) => Number = number;
        //It is also works.
        /// <summary>
        /// Implement BFS to find all connected slices.
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="coordinates"></param>
        /// <returns></returns>
        private static IEnumerable<Coordinates> GetNeighbours(ImmutableHashSet<Coordinates> schema, Coordinates coordinates)
        {
            var up = new Coordinates(x: coordinates.X, y: coordinates.Y + 1);
            if (schema.Contains(up)) yield return up;
            if (coordinates.Y != 0)
            {
                var down = new Coordinates(x: coordinates.X, y: coordinates.Y - 1);
                if (schema.Contains(down)) yield return down;
            }
            if (coordinates.X != 0)
            {
                var left = new Coordinates(x: coordinates.X - 1, y: coordinates.Y);
                if (schema.Contains(left)) yield return left;
            }
            var right = new Coordinates (x: coordinates.X + 1, y: coordinates.Y);
            if (schema.Contains(right)) yield return right;
        }
    }
    public sealed record SofaCreateCommand : BookableElementCreateCommand
    {
        public IReadOnlyCollection<SofaSlice> Slices;
        public SofaCreateCommand(Hall hall, string row, string number, IReadOnlyCollection<SofaSlice> slices) : base(hall, row, number)
        {
            if (slices is null || slices.Count == 0)
                throw new ArgumentException("Slices are not specified!");
            Slices = slices;
        }
    }
    public abstract record BookableElementCreateCommand
    {
        public Hall Hall;
        public string Row;
        public string Number;
        public BookableElementCreateCommand(Hall hall, string row, string number)
        {
            ArgumentNullException.ThrowIfNull(hall);
            if (string.IsNullOrWhiteSpace(row) || string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Row or/and number can't be null or empty!");
            if (hall.IsDeleted)
                throw new ArgumentException("Can't add the sofa in the deleted hall!");
            Hall = hall;
            Row = row;
            Number = number;
        }
    }
}