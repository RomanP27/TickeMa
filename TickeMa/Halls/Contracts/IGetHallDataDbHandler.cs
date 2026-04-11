using TickeMa.Core.ValueObjects;
using TickeMa.Halls.Queries;

namespace TickeMa.Halls.Contracts
{
    public interface IGetHallDataDbHandler
    {
        Task<Result<HallDataDto>> HandleAsync(Guid hallId, CancellationToken token = default, bool ignoreQueryFilters = false);
    }
}