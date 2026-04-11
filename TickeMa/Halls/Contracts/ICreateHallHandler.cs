using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Halls.Contracts
{
    public interface ICreateHallHandler
    {
        Task<Result<Hall>> HandleAsync(string name, CancellationToken token = default);
    }
}
