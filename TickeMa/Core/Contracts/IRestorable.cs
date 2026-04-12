namespace TickeMa.Core.Contracts
{
    public interface IRestorable<T>
    {
        T Restore();
    }
    public interface IRestorable<T, TContext>
    {
        T Restore(TContext context);
    }
}