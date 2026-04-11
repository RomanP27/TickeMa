using TickeMa.Core.ValueObjects;

namespace TickeMa.Halls.Contracts
{
    public interface IDeleteHallHandler
    {
        Task<Result<bool>> HandleAsync(Guid hallId, CancellationToken token = default);
    }
}
