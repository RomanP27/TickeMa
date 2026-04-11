using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Halls.Contracts
{
    public interface IRenameHallHandler
    {
        Task<Result<Hall>> HandleAsync(Guid hallId, string newName, CancellationToken token = default);
    }
}
