namespace TickeMa.Core.Booking
{
    [Flags]
    public enum ElementState : byte
    {
        None = 0, //Base
        /// <summary>
        /// If not exists - it is deleted
        /// </summary>
        Available = 1 << 0,
        /// <summary>
        /// Is element using in sessions at this moment
        /// </summary>
        Using = 1 << 1,
        /// <summary>
        /// Is element has booking history
        /// </summary>
        HasHistory = 1 << 2,
    }
}
