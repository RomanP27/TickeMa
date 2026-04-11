using Microsoft.EntityFrameworkCore;
using TickeMa.Core.Database;
using TickeMa.Core.Enums;
using TickeMa.Core.Schema;
using TickeMa.Core.ValueObjects;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Queries
{
    public class GetHallDataDbHandler(ServerDbContext db, ILogger<IGetHallDataDbHandler> logger) : IGetHallDataDbHandler
    {
        public async Task<Result<HallDataDto>> HandleAsync(Guid hallId, CancellationToken token = default, bool ignoreQueryFilters = false)
        {
            var halls = ignoreQueryFilters ? db.Halls.IgnoreQueryFilters() : db.Halls;
            var hall = await halls.AsNoTracking().Include(x => x.Schema).SingleOrDefaultAsync(x => x.Id == hallId, token);
            if (hall is null)
            {
                logger.LogError("Hall with id {HallId} not found", hallId);
                return Result<HallDataDto>.CreateFailed($"Hall with id {hallId} not found", ResultType.NotFound);
            }
            return Result<HallDataDto>.CreateSuccess(new HallDataDto(hall.Name, hall.Id, hall.Status,
                hall.Schema.Select(element =>
                {
                    Coordinates cord = element.Coordinates;
                    return element switch
                    {
                        Seat seat => new SeatDto(
                            Id: seat.Id,
                            Coordinates: cord,
                            Row: seat.Row,
                            Number: seat.Number,
                            State: seat.State,
                            Category: seat.Category),
                        _ => new HallElementDto(
                            Id: element.Id,
                            Coordinates: cord)
                    };
                })
                .ToList())
            );
        }
    }
    public record HallDataDto(string Name, Guid Id, HallStatus Status, IReadOnlyCollection<HallElementDto> Elements);

    public record HallElementDto(Guid Id, Coordinates Coordinates);

    public record SeatDto(Guid Id, Coordinates Coordinates, string Row, string Number, SeatState State, SeatCategory Category) : HallElementDto(Id, Coordinates);
}
