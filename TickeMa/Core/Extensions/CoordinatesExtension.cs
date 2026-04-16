using System.Collections.Immutable;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Core.Extensions
{
    public static class CoordinatesExtension
    {
        private static readonly (int Dx, int Dy)[] _offsetArray = { (0, -1), (0, +1), (-1, 0), (+1, 0) };
        public static IEnumerable<Coordinates> GetNeighbours(this Coordinates cord, IReadOnlyCollection<Coordinates> schema)
        {
            foreach (var offset in _offsetArray)
            {
                if (!Coordinates.TryCreate((int)cord.X + offset.Dx, (int)cord.Y + offset.Dy, out var result))
                    continue;
                if (!schema.Contains(result)) continue;
                yield return result;
            }
        }
    }
}