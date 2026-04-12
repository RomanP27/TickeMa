namespace TickeMa.Core.Contracts
{
    public interface IDeletable : IHaveDeleteStatus
    {
        void MarkAsDeleted();
    }
    public interface IDeletable<Tcontext> : IHaveDeleteStatus
    {
        void MarkAsDeleted(Tcontext context);
    }
}