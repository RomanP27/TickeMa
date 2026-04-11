namespace TickeMa.Core.ValueObjects
{
    public readonly record struct Coordinates
    {
        public int X { get; init; }
        public int Y { get; init; }

        public Coordinates(int x, int y)
        {
            if (x < 0 || y < 0)
                throw new ArgumentException("Coordinates cannot be negative");
            X = x;
            Y = y;
        }
    }
}