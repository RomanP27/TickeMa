using System.Collections.Immutable;
using TickeMa.Core.Contracts;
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
        private List<ChildPoint> _childs = [];
        public bool IsDeleted  { get; private set;  }
        public IReadOnlyCollection<ChildPoint> Childs => _childs;
        private Sofa() { }

        //Works.
        /// <summary>
        /// Create the sofa.
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Thrown when there are collisions or disconnected slices.</exception>
        public static Sofa CreateSofa(SofaCreateCommand cmd)
        {
            var currentSchema = cmd.Cords.ToImmutableHashSet();
            if (currentSchema.Count < cmd.Cords.Count) throw new ArgumentException("Collisions are discovered!");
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
            var sofa = Create(() => new Sofa(), cmd);
            sofa._childs.AddRange(cmd.Cords.Select(cord => ChildPoint.Create(new ChildPointCreateCommand(cord, sofa, Schema.ElementType.SofaSlice))));
            return sofa;
        }
        //Works.
        /// <summary>
        /// Mark object and slices as deleted.
        /// </summary>
        public void MarkAsDeleted()
        {
            foreach (var child in Childs)
            {
                child.MarkAsDeleted(this);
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
            foreach (var child in Childs)
            {
                child.Restore(this);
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
}