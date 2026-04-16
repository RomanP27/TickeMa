namespace TickeMa.Core.ValueObjects
{
    public readonly record struct Coordinates 
    {
        public uint X { get; init; }
        public uint Y { get; init; }
        public const int MinX = 0;
        public const int MinY = 0;
        public const int MaxX = 256;
        public const int MaxY = 256;
        private Coordinates(uint x, uint y) {  X = x; Y = y; }
        public static bool TryCreate(int x, int y, out Coordinates result)
        {
            if (x < MinX || y < MinY || x > MaxX || y > MaxY) { result = default; return false; }
                result = new(x: (uint)x, y: (uint)y); return true;
        }
    }
}