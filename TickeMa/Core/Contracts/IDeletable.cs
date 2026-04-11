namespace TickeMa.Core.Contracts
{
    public interface IDeletable : IHaveDeleteStatus
    {
        void MarkAsDeleted();
    }
}