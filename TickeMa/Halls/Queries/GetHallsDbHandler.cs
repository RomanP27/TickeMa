using Microsoft.EntityFrameworkCore;
using TickeMa.Core.Database;
using TickeMa.Core.Enums;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Queries
{
    public class GetHallsDbHandler(ServerDbContext db) : IGetHallsDbHandler
    {
        public async Task<IReadOnlyCollection<HallDto>> HandleAsync(CancellationToken token = default, bool ignoreQueryFilters = false)
        {
            var halls = ignoreQueryFilters ? db.Halls.IgnoreQueryFilters() : db.Halls;
            return await halls.AsNoTracking()
                .Select(x => new HallDto(x.Name, x.Id, x.Status))
                .ToListAsync(token);
        }
           
    }
    public record HallDto(string Name, Guid Id, HallStatus Status);
}
