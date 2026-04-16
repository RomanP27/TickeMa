using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Extensions
{
    public static class AlgorytmExtensions
    {
        public static bool CheckRelationsUsingBFS(this IReadOnlyCollection<Coordinates> schema)
        {
            if (schema.Count == 0) return true;
            var currentSchema = schema.ToHashSet();
            if (currentSchema.Count < schema.Count) throw new ArgumentException("Collisions are discovered!");
            var verifiedSchema = new HashSet<Coordinates>();
            var queue = new Queue<Coordinates>();
            var startNode = currentSchema.First();
            queue.Enqueue(startNode);
            verifiedSchema.Add(startNode);
            while (queue.Count > 0)
            {
                var cord = queue.Dequeue();
                foreach (var neighbour in cord.GetNeighbours(currentSchema))
                {
                    if (verifiedSchema.Add(neighbour))
                        queue.Enqueue(neighbour);
                }
            }
            return verifiedSchema.Count == currentSchema.Count;
        }
    }
}