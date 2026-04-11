using TickeMa.Core.Booking;
using TickeMa.Core.Contracts;

namespace TickeMa.Core.Schema
{
    public class SofaSlice : HallElement, IHaveDeleteStatus
    {
        public Guid SofaId { get; private set; }
        public Sofa Sofa { get; private set; }
        public bool IsDeleted {  get; private set; }
        private SofaSlice() : base() { }
        public void SetDeleteStatus(Sofa sofa)
        {
            ArgumentNullException.ThrowIfNull(sofa);
            if (SofaId != sofa.Id) throw new InvalidOperationException("This slice does not belong to this sofa!");
            IsDeleted = true;
        }
        public SofaSlice Restore(Sofa sofa)
        {
            ArgumentNullException.ThrowIfNull(sofa);
            if (SofaId != sofa.Id) throw new InvalidOperationException("This slice does not belong to this sofa!");
            IsDeleted = false;
            return this;
        }
        public static SofaSlice Create(SofaSliceCreateCommand command) => 
            Create(() => new SofaSlice { Sofa = command.Sofa, SofaId = command.Sofa.Id }, command);
    }
}