using TickeMa.Core.Domain;
using TickeMa.Halls.Queries;

namespace TickeMa.Halls.Contracts
{
    public interface IGetHallsDbHandler
    {
        Task<IReadOnlyCollection<HallDto>> HandleAsync(CancellationToken token = default, bool ignoreQueryFilters = false);
    }
}
